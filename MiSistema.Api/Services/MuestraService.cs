using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IMuestraService
{
    Task<List<MuestraDto>> ListarAsync(int? asesor, int? cliente, int? estado);
    Task<MuestraDto?> ObtenerAsync(int codigo);
    Task<(MuestraDto? Muestra, string? Error)> CrearAsync(MuestraCrearDto dto);
    Task<(MuestraDto? Muestra, string? Error)> ActualizarAsync(int codigo, MuestraEditarDto dto);
    Task<List<EstadoMuestraDto>> ListarEstadosAsync();
}

public class MuestraService : IMuestraService
{
    private readonly ComercialContext _db;
    public MuestraService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tblmuestra, MuestraDto>> Mapa = m => new MuestraDto
    {
        Codigo = m.Codigo,
        Fecha = m.Fecha,
        Cliente = m.Cliente,
        ClienteNombre = m.ClienteNavigation.Nombre,
        Asesor = m.Asesor,
        AsesorNombre = m.AsesorNavigation.Nombres + " " + m.AsesorNavigation.Apellidos,
        Nit = m.Nit,
        Contacto = m.Contacto,
        Celular = m.Celular,
        Direccion = m.Direccion,
        Ciudad = m.Ciudad,
        CiudadNombre = m.CiudadNavigation.Nombre,
        Estado = m.Estado,
        EstadoNombre = m.EstadoNavigation.Nombre,
        ComentariosAsesor = m.Comentariosasesor,
        ComentariosOficina = m.Comentariosoficina,
        ComentariosGerencia = m.Comentariosgerencia,
        GeneroVenta = m.Generoventa,
        Cantidad = m.Cantidad,
        Detalles = m.Tbldetallemuestras
            .OrderBy(d => d.Codigo)
            .Select(d => new MuestraDetalleDto
            {
                Codigo = d.Codigo,
                Sustrato = d.Sustrato,
                // El sustrato es opcional (solo aplica a lámina)
                SustratoNombre = d.SustratoNavigation == null ? null : d.SustratoNavigation.Nombre,
                DescripcionMuestra = d.Descripcionmuestra,
                Color = d.Color,
                ColorDescripcion = d.ColorNavigation.Descripcion,
                Cantidad = d.Cantidad,
                Lamina = d.Lamina,
                Polvo = d.Polvo
            }).ToList()
    };

    public Task<List<EstadoMuestraDto>> ListarEstadosAsync() =>
        _db.Tblestadomuestras.AsNoTracking()
            .OrderBy(e => e.Codigo)
            .Select(e => new EstadoMuestraDto { Codigo = e.Codigo, Nombre = e.Nombre })
            .ToListAsync();

    public async Task<List<MuestraDto>> ListarAsync(int? asesor, int? cliente, int? estado)
    {
        var consulta = _db.Tblmuestras.AsNoTracking();
        if (asesor.HasValue) consulta = consulta.Where(m => m.Asesor == asesor);
        if (cliente.HasValue) consulta = consulta.Where(m => m.Cliente == cliente);
        if (estado.HasValue) consulta = consulta.Where(m => m.Estado == estado);

        return await consulta.OrderByDescending(m => m.Fecha).Select(Mapa).ToListAsync();
    }

    public Task<MuestraDto?> ObtenerAsync(int codigo) =>
        _db.Tblmuestras.AsNoTracking()
            .Where(m => m.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    // Valida referencias y devuelve las líneas limpias
    private async Task<(List<MuestraDetalleCrearDto>? Lineas, string? Error)> ValidarAsync(MuestraCrearDto dto)
    {
        if (!await _db.Tblclientes.AnyAsync(c => c.Codigo == dto.Cliente))
            return (null, "El cliente no existe.");
        if (!await _db.Tblasesors.AnyAsync(a => a.Codigo == dto.Asesor))
            return (null, "El asesor no existe.");
        if (!await _db.Tblciudads.AnyAsync(c => c.Codigo == dto.Ciudad.Trim()))
            return (null, "La ciudad no existe.");

        var lineas = dto.Detalles
            .Select(d => new MuestraDetalleCrearDto
            {
                Codigo = d.Codigo,
                // Sin lámina no hay sustrato
                Sustrato = d.Lamina ? d.Sustrato : null,
                DescripcionMuestra = d.DescripcionMuestra?.Trim(),
                Color = d.Color.Trim(),
                Cantidad = d.Cantidad,
                Lamina = d.Lamina,
                Polvo = d.Polvo
            })
            .ToList();

        if (lineas.Count == 0)
            return (null, "Agregue al menos una línea.");
        if (lineas.Any(l => l.Color.Length == 0))
            return (null, "Hay una línea sin color.");
        if (lineas.Any(l => !l.Lamina && !l.Polvo))
            return (null, "Cada línea debe ser en lámina, en polvo o ambas.");
        if (lineas.Any(l => l.Lamina && l.Sustrato is null))
            return (null, "Hay una línea en lámina sin sustrato.");
        if (lineas.Any(l => l.Cantidad <= 0 || l.Cantidad > 999))
            return (null, "Todas las cantidades deben estar entre 0.01 y 999.");

        var colores = lineas.Select(l => l.Color).Distinct().ToList();
        var coloresExistentes = await _db.Tblcolors
            .Where(c => colores.Contains(c.Codigo))
            .Select(c => c.Codigo)
            .ToListAsync();
        var coloresFaltantes = colores.Except(coloresExistentes).ToList();
        if (coloresFaltantes.Count > 0)
            return (null, $"Colores que no existen: {string.Join(", ", coloresFaltantes)}.");

        var sustratos = lineas.Where(l => l.Sustrato.HasValue).Select(l => l.Sustrato!.Value).Distinct().ToList();
        if (sustratos.Count > 0)
        {
            var sustratosExistentes = await _db.Tblsustratos
                .Where(s => sustratos.Contains(s.Codigo))
                .Select(s => s.Codigo)
                .ToListAsync();
            if (sustratos.Except(sustratosExistentes).Any())
                return (null, "Hay un sustrato que no existe.");
        }

        return (lineas, null);
    }

    public async Task<(MuestraDto? Muestra, string? Error)> CrearAsync(MuestraCrearDto dto)
    {
        var (lineas, error) = await ValidarAsync(dto);
        if (error is not null) return (null, error);

        // Fecha y Estado no se asignan: la base usa sus valores por defecto
        var muestra = new Tblmuestra
        {
            Cliente = dto.Cliente,
            Asesor = dto.Asesor,
            Nit = dto.Nit.Trim(),
            Contacto = dto.Contacto.Trim(),
            Celular = dto.Celular.Trim(),
            Direccion = dto.Direccion.Trim(),
            Ciudad = dto.Ciudad.Trim(),
            Comentariosasesor = dto.ComentariosAsesor?.Trim()
        };
        foreach (var l in lineas!)
            muestra.Tbldetallemuestras.Add(NuevaLinea(l));

        _db.Tblmuestras.Add(muestra);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(muestra.Codigo), null);
    }

    // (null, null) = la muestra no existe
    public async Task<(MuestraDto? Muestra, string? Error)> ActualizarAsync(int codigo, MuestraEditarDto dto)
    {
        var muestra = await _db.Tblmuestras
            .Include(m => m.Tbldetallemuestras)
            .FirstOrDefaultAsync(m => m.Codigo == codigo);
        if (muestra is null) return (null, null);

        if (!await _db.Tblestadomuestras.AnyAsync(e => e.Codigo == dto.Estado))
            return (null, "El estado no existe.");

        var (lineas, error) = await ValidarAsync(dto);
        if (error is not null) return (null, error);
        lineas ??= new();

        // Una línea con código debe pertenecer a esta muestra
        var codigosActuales = muestra.Tbldetallemuestras.Select(d => d.Codigo).ToHashSet();
        if (lineas.Any(l => l.Codigo != 0 && !codigosActuales.Contains(l.Codigo)))
            return (null, "Una de las líneas no pertenece a esta muestra.");
        if (lineas.Where(l => l.Codigo != 0).GroupBy(l => l.Codigo).Any(g => g.Count() > 1))
            return (null, "Hay líneas repetidas.");

        muestra.Cliente = dto.Cliente;
        muestra.Asesor = dto.Asesor;
        muestra.Nit = dto.Nit.Trim();
        muestra.Contacto = dto.Contacto.Trim();
        muestra.Celular = dto.Celular.Trim();
        muestra.Direccion = dto.Direccion.Trim();
        muestra.Ciudad = dto.Ciudad.Trim();
        muestra.Estado = dto.Estado;
        muestra.Comentariosasesor = dto.ComentariosAsesor?.Trim();
        muestra.Comentariosoficina = dto.ComentariosOficina?.Trim();
        muestra.Comentariosgerencia = dto.ComentariosGerencia?.Trim();
        muestra.Generoventa = dto.GeneroVenta;
        muestra.Cantidad = dto.Cantidad;

        // Quitar las líneas que ya no vienen
        var codigosEnviados = lineas.Where(l => l.Codigo != 0).Select(l => l.Codigo).ToHashSet();
        var quitar = muestra.Tbldetallemuestras.Where(d => !codigosEnviados.Contains(d.Codigo)).ToList();
        _db.Tbldetallemuestras.RemoveRange(quitar);

        // Actualizar las existentes
        foreach (var l in lineas.Where(l => l.Codigo != 0))
        {
            var d = muestra.Tbldetallemuestras.First(x => x.Codigo == l.Codigo);
            d.Sustrato = l.Sustrato;
            d.Descripcionmuestra = l.DescripcionMuestra;
            d.Color = l.Color;
            d.Cantidad = l.Cantidad;
            d.Lamina = l.Lamina;
            d.Polvo = l.Polvo;
        }

        // Agregar las nuevas
        foreach (var l in lineas.Where(l => l.Codigo == 0))
            muestra.Tbldetallemuestras.Add(NuevaLinea(l));

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }

    private static Tbldetallemuestra NuevaLinea(MuestraDetalleCrearDto l) => new()
    {
        Sustrato = l.Sustrato,
        Descripcionmuestra = l.DescripcionMuestra,
        Color = l.Color,
        Cantidad = l.Cantidad,
        Lamina = l.Lamina,
        Polvo = l.Polvo
    };
}