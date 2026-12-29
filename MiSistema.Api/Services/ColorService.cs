using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IColorService
{
    Task<List<ColorDto>> ListarAsync();
    Task<ColorDto?> ObtenerAsync(string codigo);
    Task<(ColorDto? Color, string? Error)> CrearAsync(ColorDto dto);
    Task<ColorDto?> ActualizarAsync(string codigo, ColorEditarDto dto);
}

public class ColorService : IColorService
{
    private readonly ComercialContext _db;
    public ColorService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tblcolor, ColorDto>> Mapa = c => new ColorDto
    {
        Codigo = c.Codigo,
        Descripcion = c.Descripcion,
        Peso = c.Peso
    };

    public Task<List<ColorDto>> ListarAsync() =>
        _db.Tblcolors.AsNoTracking().OrderBy(c => c.Codigo).Select(Mapa).ToListAsync();

    public Task<ColorDto?> ObtenerAsync(string codigo) =>
        _db.Tblcolors.AsNoTracking()
            .Where(c => c.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    public async Task<(ColorDto? Color, string? Error)> CrearAsync(ColorDto dto)
    {
        var codigo = dto.Codigo.Trim();

        if (await _db.Tblcolors.AnyAsync(c => c.Codigo.ToLower() == codigo.ToLower()))
            return (null, "Ya existe un color con ese código.");

        _db.Tblcolors.Add(new Tblcolor
        {
            Codigo = codigo,
            Descripcion = dto.Descripcion.Trim(),
            Peso = dto.Peso
        });
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }

    // null = el color no existe
    public async Task<ColorDto?> ActualizarAsync(string codigo, ColorEditarDto dto)
    {
        var color = await _db.Tblcolors.FindAsync(codigo);
        if (color is null) return null;

        color.Descripcion = dto.Descripcion.Trim();
        color.Peso = dto.Peso;
        await _db.SaveChangesAsync();

        return await ObtenerAsync(codigo);
    }
}