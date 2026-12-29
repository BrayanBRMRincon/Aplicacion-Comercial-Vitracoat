using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IDepartamentoService
{
    Task<List<DepartamentoDto>> ListarAsync(string? pais = null);
    Task<DepartamentoDto?> ObtenerAsync(string codigo);
    Task<(DepartamentoDto? Departamento, string? Error)> CrearAsync(DepartamentoCrearDto dto);
    Task<(DepartamentoDto? Departamento, string? Error)> ActualizarAsync(string codigo, DepartamentoEditarDto dto);
}

public class DepartamentoService : IDepartamentoService
{
    private readonly ComercialContext _db;
    public DepartamentoService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tbldepartamento, DepartamentoDto>> Mapa = d => new DepartamentoDto
    {
        Codigo = d.Codigo,
        Nombre = d.Nombre ?? "",
        Pais = d.Pais,
        PaisNombre = d.PaisNavigation.Nombre
    };

    public async Task<List<DepartamentoDto>> ListarAsync(string? pais = null)
    {
        var consulta = _db.Tbldepartamentos.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(pais))
        {
            var codigoPais = pais.Trim().ToUpper();
            consulta = consulta.Where(d => d.Pais == codigoPais);
        }
        return await consulta.OrderBy(d => d.Nombre).Select(Mapa).ToListAsync();
    }

    public Task<DepartamentoDto?> ObtenerAsync(string codigo) =>
        _db.Tbldepartamentos.AsNoTracking()
            .Where(d => d.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    public async Task<(DepartamentoDto? Departamento, string? Error)> CrearAsync(DepartamentoCrearDto dto)
    {
        var codigo = dto.Codigo.Trim();
        var pais = dto.Pais.Trim().ToUpper();
        var nombre = dto.Nombre.Trim();

        if (await _db.Tbldepartamentos.AnyAsync(d => d.Codigo == codigo))
            return (null, "Ya existe un departamento con ese código.");
        if (!await _db.Set<Tblpais>().AnyAsync(p => p.Codigo == pais))
            return (null, "El país no existe.");
        if (await _db.Tbldepartamentos.AnyAsync(d => d.Pais == pais && (d.Nombre ?? "").ToLower() == nombre.ToLower()))
            return (null, "Ya existe un departamento con ese nombre en el país.");

        _db.Tbldepartamentos.Add(new Tbldepartamento { Codigo = codigo, Nombre = nombre, Pais = pais });
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }

    // (null, null) = el departamento no existe
    public async Task<(DepartamentoDto? Departamento, string? Error)> ActualizarAsync(string codigo, DepartamentoEditarDto dto)
    {
        var departamento = await _db.Tbldepartamentos.FindAsync(codigo);
        if (departamento is null) return (null, null);

        var pais = dto.Pais.Trim().ToUpper();
        var nombre = dto.Nombre.Trim();

        if (!await _db.Set<Tblpais>().AnyAsync(p => p.Codigo == pais))
            return (null, "El país no existe.");
        if (await _db.Tbldepartamentos.AnyAsync(d => d.Codigo != codigo && d.Pais == pais && (d.Nombre ?? "").ToLower() == nombre.ToLower()))
            return (null, "Ya existe otro departamento con ese nombre en el país.");

        departamento.Nombre = nombre;
        departamento.Pais = pais;
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }
}