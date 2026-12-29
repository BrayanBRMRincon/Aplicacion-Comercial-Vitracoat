using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface ICiudadService
{
    Task<List<CiudadDto>> ListarAsync(string? departamento = null, string? buscar = null);
    Task<CiudadDto?> ObtenerAsync(string codigo);
    Task<(CiudadDto? Ciudad, string? Error)> CrearAsync(CiudadCrearDto dto);
    Task<(CiudadDto? Ciudad, string? Error)> ActualizarAsync(string codigo, CiudadEditarDto dto);
}

public class CiudadService : ICiudadService
{
    private readonly ComercialContext _db;
    public CiudadService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tblciudad, CiudadDto>> Mapa = c => new CiudadDto
    {
        Codigo = c.Codigo,
        Nombre = c.Nombre,
        Departamento = c.Departamento,
        DepartamentoNombre = c.DepartamentoNavigation.Nombre ?? ""
    };

    public async Task<List<CiudadDto>> ListarAsync(string? departamento = null, string? buscar = null)
    {
        var consulta = _db.Tblciudads.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(departamento))
        {
            var codigoDpto = departamento.Trim();
            consulta = consulta.Where(c => c.Departamento == codigoDpto);
        }

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var patron = $"%{buscar.Trim()}%";
            consulta = consulta.Where(c => EF.Functions.ILike(c.Nombre, patron));
        }

        return await consulta.OrderBy(c => c.Nombre).Select(Mapa).ToListAsync();
    }

    public Task<CiudadDto?> ObtenerAsync(string codigo) =>
        _db.Tblciudads.AsNoTracking()
            .Where(c => c.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    public async Task<(CiudadDto? Ciudad, string? Error)> CrearAsync(CiudadCrearDto dto)
    {
        var codigo = dto.Codigo.Trim();
        var departamento = dto.Departamento.Trim();

        if (!codigo.StartsWith(departamento))
            return (null, "El código de la ciudad debe empezar con el código del departamento.");
        if (await _db.Tblciudads.AnyAsync(c => c.Codigo == codigo))
            return (null, "Ya existe una ciudad con ese código.");
        if (!await _db.Tbldepartamentos.AnyAsync(d => d.Codigo == departamento))
            return (null, "El departamento no existe.");

        _db.Tblciudads.Add(new Tblciudad
        {
            Codigo = codigo,
            Nombre = dto.Nombre.Trim(),
            Departamento = departamento
        });
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }

    // (null, null) = la ciudad no existe
    public async Task<(CiudadDto? Ciudad, string? Error)> ActualizarAsync(string codigo, CiudadEditarDto dto)
    {
        var ciudad = await _db.Tblciudads.FindAsync(codigo);
        if (ciudad is null) return (null, null);

        var departamento = dto.Departamento.Trim();

        if (!codigo.StartsWith(departamento))
            return (null, "El código de la ciudad no corresponde a ese departamento.");
        if (!await _db.Tbldepartamentos.AnyAsync(d => d.Codigo == departamento))
            return (null, "El departamento no existe.");

        ciudad.Nombre = dto.Nombre.Trim();
        ciudad.Departamento = departamento;
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }
}