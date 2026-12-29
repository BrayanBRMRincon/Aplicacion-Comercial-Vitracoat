using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IClienteService
{
    Task<List<ClienteDto>> ListarAsync(int? asesor = null);
    Task<ClienteDto?> ObtenerAsync(int codigo);
    Task<(ClienteDto? Cliente, string? Error)> CrearAsync(ClienteCrearDto dto);
    Task<(ClienteDto? Cliente, string? Error)> ActualizarAsync(int codigo, ClienteCrearDto dto);
}

public class ClienteService : IClienteService
{
    private readonly ComercialContext _db;
    public ClienteService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tblcliente, ClienteDto>> Mapa = c => new ClienteDto
    {
        Codigo = c.Codigo,
        Nit = c.Nit,
        Nombre = c.Nombre,
        Contacto = c.Contacto,
        Celular = c.Celular,
        Direccion = c.Direccion,
        Ciudad = c.Ciudad,
        CiudadNombre = c.CiudadNavigation.Nombre,
        Asesor = c.Asesor,
        AsesorNombre = c.AsesorNavigation.Nombres + " " + c.AsesorNavigation.Apellidos,
        Observacioncliente = c.Observacioncliente
    };

    public async Task<List<ClienteDto>> ListarAsync(int? asesor = null)
    {
        var consulta = _db.Tblclientes.AsNoTracking();
        if (asesor is not null) consulta = consulta.Where(c => c.Asesor == asesor);
        return await consulta.OrderBy(c => c.Nombre).Select(Mapa).ToListAsync();
    }

    public Task<ClienteDto?> ObtenerAsync(int codigo) =>
        _db.Tblclientes.AsNoTracking()
            .Where(c => c.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    public async Task<(ClienteDto? Cliente, string? Error)> CrearAsync(ClienteCrearDto dto)
    {
        var nit = dto.Nit.Trim();

        if (await _db.Tblclientes.AnyAsync(c => c.Nit == nit))
            return (null, "Ya existe un cliente con ese NIT.");
        if (!await _db.Tblciudads.AnyAsync(c => c.Codigo == dto.Ciudad))
            return (null, "La ciudad no existe.");
        if (!await _db.Tblasesors.AnyAsync(a => a.Codigo == dto.Asesor))
            return (null, "El asesor no existe.");

        var cliente = new Tblcliente
        {
            Nit = nit,
            Nombre = dto.Nombre.Trim(),
            Contacto = dto.Contacto.Trim(),
            Celular = dto.Celular.Trim(),
            Direccion = dto.Direccion.Trim(),
            Ciudad = dto.Ciudad,
            Asesor = dto.Asesor,
            Observacioncliente = dto.Observacioncliente?.Trim()
        };

        _db.Tblclientes.Add(cliente);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(cliente.Codigo), null);
    }

    // (null, null) = el cliente no existe
    public async Task<(ClienteDto? Cliente, string? Error)> ActualizarAsync(int codigo, ClienteCrearDto dto)
    {
        var cliente = await _db.Tblclientes.FindAsync(codigo);
        if (cliente is null) return (null, null);

        var nit = dto.Nit.Trim();
        if (await _db.Tblclientes.AnyAsync(c => c.Codigo != codigo && c.Nit == nit))
            return (null, "Ya existe otro cliente con ese NIT.");
        if (!await _db.Tblciudads.AnyAsync(c => c.Codigo == dto.Ciudad))
            return (null, "La ciudad no existe.");
        if (!await _db.Tblasesors.AnyAsync(a => a.Codigo == dto.Asesor))
            return (null, "El asesor no existe.");

        cliente.Nit = nit;
        cliente.Nombre = dto.Nombre.Trim();
        cliente.Contacto = dto.Contacto.Trim();
        cliente.Celular = dto.Celular.Trim();
        cliente.Direccion = dto.Direccion.Trim();
        cliente.Ciudad = dto.Ciudad;
        cliente.Asesor = dto.Asesor;
        cliente.Observacioncliente = dto.Observacioncliente?.Trim();
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }
}