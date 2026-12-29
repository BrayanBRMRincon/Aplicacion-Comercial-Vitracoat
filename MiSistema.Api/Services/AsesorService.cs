using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IAsesorService
{
    Task<List<AsesorDto>> ListarAsync();
    Task<AsesorDto?> ObtenerAsync(int codigo);
    Task<(AsesorDto? Asesor, string? Error)> CrearAsync(AsesorCrearDto dto);
    Task<(AsesorDto? Asesor, string? Error)> ActualizarAsync(int codigo, AsesorCrearDto dto);
}

public class AsesorService : IAsesorService
{
    private readonly ComercialContext _db;
    public AsesorService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tblasesor, AsesorDto>> Mapa = a => new AsesorDto
    {
        Codigo = a.Codigo,
        Correo = a.Correo,
        Nombres = a.Nombres,
        Apellidos = a.Apellidos,
        Celular = a.Celular
    };

    public Task<List<AsesorDto>> ListarAsync() =>
        _db.Tblasesors.AsNoTracking()
            .OrderBy(a => a.Nombres).ThenBy(a => a.Apellidos)
            .Select(Mapa)
            .ToListAsync();

    public Task<AsesorDto?> ObtenerAsync(int codigo) =>
        _db.Tblasesors.AsNoTracking()
            .Where(a => a.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    public async Task<(AsesorDto? Asesor, string? Error)> CrearAsync(AsesorCrearDto dto)
    {
        var correo = dto.Correo.Trim().ToLower();

        if (await _db.Tblasesors.AnyAsync(a => a.Correo.ToLower() == correo))
            return (null, "Ya existe un asesor con ese correo.");

        var asesor = new Tblasesor
        {
            Correo = correo,
            Nombres = dto.Nombres.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Celular = dto.Celular.Trim()
        };

        _db.Tblasesors.Add(asesor);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(asesor.Codigo), null);
    }

    // (null, null) = el asesor no existe
    public async Task<(AsesorDto? Asesor, string? Error)> ActualizarAsync(int codigo, AsesorCrearDto dto)
    {
        var asesor = await _db.Tblasesors.FindAsync(codigo);
        if (asesor is null) return (null, null);

        var correo = dto.Correo.Trim().ToLower();
        if (await _db.Tblasesors.AnyAsync(a => a.Codigo != codigo && a.Correo.ToLower() == correo))
            return (null, "Ya existe otro asesor con ese correo.");

        asesor.Correo = correo;
        asesor.Nombres = dto.Nombres.Trim();
        asesor.Apellidos = dto.Apellidos.Trim();
        asesor.Celular = dto.Celular.Trim();
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }
}