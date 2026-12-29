using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IPaisService
{
    Task<List<PaisDto>> ListarAsync();
    Task<PaisDto?> ObtenerAsync(string codigo);
    Task<(PaisDto? Pais, string? Error)> CrearAsync(PaisDto dto);
    Task<(PaisDto? Pais, string? Error)> ActualizarAsync(string codigo, PaisEditarDto dto);
}

public class PaisService : IPaisService
{
    private readonly ComercialContext _db;
    public PaisService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tblpais, PaisDto>> Mapa = p => new PaisDto
    {
        Codigo = p.Codigo,
        Nombre = p.Nombre
    };

    public Task<List<PaisDto>> ListarAsync() =>
        _db.Set<Tblpais>().AsNoTracking().OrderBy(p => p.Nombre).Select(Mapa).ToListAsync();

    public Task<PaisDto?> ObtenerAsync(string codigo) =>
        _db.Set<Tblpais>().AsNoTracking()
            .Where(p => p.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    public async Task<(PaisDto? Pais, string? Error)> CrearAsync(PaisDto dto)
    {
        var codigo = dto.Codigo.Trim().ToUpper();
        var nombre = dto.Nombre.Trim();

        if (await _db.Set<Tblpais>().AnyAsync(p => p.Codigo == codigo))
            return (null, "Ya existe un país con ese código.");
        if (await _db.Set<Tblpais>().AnyAsync(p => p.Nombre.ToLower() == nombre.ToLower()))
            return (null, "Ya existe un país con ese nombre.");

        _db.Set<Tblpais>().Add(new Tblpais { Codigo = codigo, Nombre = nombre });
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }

    // (null, null) = el país no existe
    public async Task<(PaisDto? Pais, string? Error)> ActualizarAsync(string codigo, PaisEditarDto dto)
    {
        var pais = await _db.Set<Tblpais>().FindAsync(codigo);
        if (pais is null) return (null, null);

        var nombre = dto.Nombre.Trim();
        if (await _db.Set<Tblpais>().AnyAsync(p => p.Codigo != codigo && p.Nombre.ToLower() == nombre.ToLower()))
            return (null, "Ya existe otro país con ese nombre.");

        pais.Nombre = nombre;
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }
}