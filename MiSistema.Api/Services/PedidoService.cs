using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IPedidoService
{
    Task<List<PedidoDto>> ListarAsync(int? asesor, int? cliente, int? estado);
    Task<PedidoDto?> ObtenerAsync(int codigo);
    Task<(PedidoDto? Pedido, string? Error)> CrearAsync(PedidoCrearDto dto);
    Task<(PedidoDto? Pedido, string? Error)> ActualizarAsync(int codigo, PedidoEditarDto dto);
    Task<List<EstadoPedidoDto>> ListarEstadosAsync();
}

public class PedidoService : IPedidoService
{
    private readonly ComercialContext _db;
    public PedidoService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tblpedido, PedidoDto>> Mapa = p => new PedidoDto
    {
        Codigo = p.Codigo,
        Fecha = p.Fecha,
        Cliente = p.Cliente,
        ClienteNombre = p.ClienteNavigation.Nombre,
        Asesor = p.Asesor,
        AsesorNombre = p.AsesorNavigation.Nombres + " " + p.AsesorNavigation.Apellidos,
        Direccion = p.Direccion,
        Ciudad = p.Ciudad,
        CiudadNombre = p.CiudadNavigation.Nombre,
        Estado = p.Estado,
        EstadoNombre = p.EstadoNavigation.Descripcion,
        ObservacionesCliente = p.Observacionescliente,
        ObservacionesAsesor = p.Observacionesasesor,
        ObservacionesFacturador = p.Observacionesfacturador,
        Detalles = p.Tbldetallepedidos
            .OrderBy(d => d.Codigo)
            .Select(d => new PedidoDetalleDto
            {
                Codigo = d.Codigo,
                Color = d.Color,
                ColorDescripcion = d.ColorNavigation.Descripcion,
                Cantidad = d.Cantidad,
                PrecioCotizacion = d.Preciocotizacion
            }).ToList()
    };

    public Task<List<EstadoPedidoDto>> ListarEstadosAsync() =>
        _db.Tblestadopedidos.AsNoTracking()
            .OrderBy(e => e.Codigo)
            .Select(e => new EstadoPedidoDto { Codigo = e.Codigo, Descripcion = e.Descripcion })
            .ToListAsync();

    public async Task<List<PedidoDto>> ListarAsync(int? asesor, int? cliente, int? estado)
    {
        var consulta = _db.Tblpedidos.AsNoTracking();
        if (asesor.HasValue) consulta = consulta.Where(p => p.Asesor == asesor);
        if (cliente.HasValue) consulta = consulta.Where(p => p.Cliente == cliente);
        if (estado.HasValue) consulta = consulta.Where(p => p.Estado == estado);

        return await consulta.OrderByDescending(p => p.Fecha).Select(Mapa).ToListAsync();
    }

    public Task<PedidoDto?> ObtenerAsync(int codigo) =>
        _db.Tblpedidos.AsNoTracking()
            .Where(p => p.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    // Valida FKs y devuelve las líneas limpias (color sin espacios)
    private async Task<(List<PedidoDetalleCrearDto>? Lineas, string? Error)> ValidarAsync(PedidoCrearDto dto)
    {
        if (!await _db.Tblclientes.AnyAsync(c => c.Codigo == dto.Cliente))
            return (null, "El cliente no existe.");
        if (!await _db.Tblasesors.AnyAsync(a => a.Codigo == dto.Asesor))
            return (null, "El asesor no existe.");
        if (!await _db.Tblciudads.AnyAsync(c => c.Codigo == dto.Ciudad.Trim()))
            return (null, "La ciudad no existe.");

        var lineas = dto.Detalles
            .Select(d => new PedidoDetalleCrearDto
            {
                Color = d.Color.Trim(),
                Cantidad = d.Cantidad,
                PrecioCotizacion = d.PrecioCotizacion
            })
            .ToList();

        if (lineas.Count == 0)
            return (null, "Agregue al menos un color.");
        if (lineas.Any(l => l.Color.Length == 0))
            return (null, "Hay una línea sin color.");
        if (lineas.Any(l => l.Cantidad <= 0))
            return (null, "Todas las cantidades deben ser mayores que 0.");
        if (lineas.Any(l => l.PrecioCotizacion < 0))
            return (null, "El precio de cotización no puede ser negativo.");

        var repetidos = lineas.GroupBy(l => l.Color).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (repetidos.Count > 0)
            return (null, $"Colores repetidos en el pedido: {string.Join(", ", repetidos)}.");

        var codigos = lineas.Select(l => l.Color).ToList();
        var existentes = await _db.Tblcolors
            .Where(c => codigos.Contains(c.Codigo))
            .Select(c => c.Codigo)
            .ToListAsync();

        var faltantes = codigos.Except(existentes).ToList();
        if (faltantes.Count > 0)
            return (null, $"Colores que no existen: {string.Join(", ", faltantes)}.");

        return (lineas, null);
    }

    public async Task<(PedidoDto? Pedido, string? Error)> CrearAsync(PedidoCrearDto dto)
    {
        var (lineas, error) = await ValidarAsync(dto);
        if (error is not null) return (null, error);

        // Fecha y Estado no se asignan: la base usa sus valores por defecto
        var pedido = new Tblpedido
        {
            Cliente = dto.Cliente,
            Asesor = dto.Asesor,
            Direccion = dto.Direccion.Trim(),
            Ciudad = dto.Ciudad.Trim(),
            Observacionescliente = dto.ObservacionesCliente?.Trim(),
            Observacionesasesor = dto.ObservacionesAsesor?.Trim(),
            Observacionesfacturador = dto.ObservacionesFacturador?.Trim()
        };
        foreach (var l in lineas!)
            pedido.Tbldetallepedidos.Add(new Tbldetallepedido
            {
                Color = l.Color,
                Cantidad = l.Cantidad,
                Preciocotizacion = l.PrecioCotizacion
            });

        _db.Tblpedidos.Add(pedido);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(pedido.Codigo), null);
    }

    // (null, null) = el pedido no existe
    public async Task<(PedidoDto? Pedido, string? Error)> ActualizarAsync(int codigo, PedidoEditarDto dto)
    {
        var pedido = await _db.Tblpedidos
            .Include(p => p.Tbldetallepedidos)
            .FirstOrDefaultAsync(p => p.Codigo == codigo);
        if (pedido is null) return (null, null);

        if (!await _db.Tblestadopedidos.AnyAsync(e => e.Codigo == dto.Estado))
            return (null, "El estado no existe.");

        var (lineas, error) = await ValidarAsync(dto);
        if (error is not null) return (null, error);

        pedido.Cliente = dto.Cliente;
        pedido.Asesor = dto.Asesor;
        pedido.Direccion = dto.Direccion.Trim();
        pedido.Ciudad = dto.Ciudad.Trim();
        pedido.Estado = dto.Estado;
        pedido.Observacionescliente = dto.ObservacionesCliente?.Trim();
        pedido.Observacionesasesor = dto.ObservacionesAsesor?.Trim();
        pedido.Observacionesfacturador = dto.ObservacionesFacturador?.Trim();

        var nuevos = lineas!.ToDictionary(l => l.Color);

        // Quitar las líneas cuyo color ya no viene
        var quitar = pedido.Tbldetallepedidos.Where(d => !nuevos.ContainsKey(d.Color.Trim())).ToList();
        _db.Tbldetallepedidos.RemoveRange(quitar);

        // Actualizar las que siguen
        foreach (var d in pedido.Tbldetallepedidos.Except(quitar))
        {
            var l = nuevos[d.Color.Trim()];
            d.Cantidad = l.Cantidad;
            d.Preciocotizacion = l.PrecioCotizacion;
        }

        // Agregar las nuevas
        var actuales = pedido.Tbldetallepedidos.Select(d => d.Color.Trim()).ToHashSet();
        foreach (var l in lineas.Where(l => !actuales.Contains(l.Color)))
            pedido.Tbldetallepedidos.Add(new Tbldetallepedido
            {
                Color = l.Color,
                Cantidad = l.Cantidad,
                Preciocotizacion = l.PrecioCotizacion
            });

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }
}