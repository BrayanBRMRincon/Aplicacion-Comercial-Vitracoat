using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IUsuarioService
{
    Task<List<UsuarioDto>> ListarAsync();
    Task<UsuarioDto?> ObtenerAsync(int codigo);
    Task<(UsuarioDto? Usuario, string? Error)> CrearAsync(UsuarioCrearDto dto);
    Task<(UsuarioDto? Usuario, string? Error)> ActualizarAsync(int codigo, UsuarioEditarDto dto, int usuarioActual);
    Task<(bool Ok, string? Error)> RestablecerClaveAsync(int codigo, RestablecerClaveDto dto);
    Task<List<CatalogoDto>> ListarRolesAsync();
}

public class UsuarioService : IUsuarioService
{
    private readonly ComercialContext _db;
    private readonly IPasswordHasher<Tblusuario> _hasher;

    public UsuarioService(ComercialContext db, IPasswordHasher<Tblusuario> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    private static readonly Expression<Func<Tblusuario, UsuarioDto>> Mapa = u => new UsuarioDto
    {
        Codigo = u.Codigo,
        Correo = u.Correo,
        Nombre = u.Nombre,
        Rol = u.Rol,
        RolNombre = u.RolNavigation.Nombre,
        Asesor = u.Asesor,
        AsesorNombre = u.AsesorNavigation == null
            ? null
            : u.AsesorNavigation.Nombres + " " + u.AsesorNavigation.Apellidos,
        Activo = u.Activo,
        Creado = u.Creado
    };

    public Task<List<CatalogoDto>> ListarRolesAsync() =>
        _db.Tblrols.AsNoTracking()
            .OrderBy(r => r.Codigo)
            .Select(r => new CatalogoDto { Codigo = r.Codigo, Nombre = r.Nombre })
            .ToListAsync();

    public Task<List<UsuarioDto>> ListarAsync() =>
        _db.Tblusuarios.AsNoTracking().OrderBy(u => u.Nombre).Select(Mapa).ToListAsync();

    public Task<UsuarioDto?> ObtenerAsync(int codigo) =>
        _db.Tblusuarios.AsNoTracking().Where(u => u.Codigo == codigo).Select(Mapa).FirstOrDefaultAsync();

    // Rol y asesor deben ser coherentes; devuelve el asesor a guardar
    private async Task<(int? Asesor, string? Error)> ValidarRolAsync(int rol, int? asesor, int? codigoUsuario)
    {
        var rolNombre = await _db.Tblrols.Where(r => r.Codigo == rol).Select(r => r.Nombre).FirstOrDefaultAsync();
        if (rolNombre is null) return (null, "El rol no existe.");

        if (rolNombre == Roles.Asesor)
        {
            if (asesor is null) return (null, "Seleccione el asesor al que corresponde este usuario.");
            if (!await _db.Tblasesors.AnyAsync(a => a.Codigo == asesor))
                return (null, "El asesor no existe.");
            if (await _db.Tblusuarios.AnyAsync(u => u.Asesor == asesor && u.Codigo != codigoUsuario))
                return (null, "Ese asesor ya tiene un usuario.");
            return (asesor, null);
        }

        return (null, null); // los demás roles no se enlazan a un asesor
    }

    public async Task<(UsuarioDto? Usuario, string? Error)> CrearAsync(UsuarioCrearDto dto)
    {
        var correo = dto.Correo.Trim();
        if (await _db.Tblusuarios.AnyAsync(u => u.Correo.ToLower() == correo.ToLower()))
            return (null, "Ya existe un usuario con ese correo.");

        var (asesor, error) = await ValidarRolAsync(dto.Rol, dto.Asesor, null);
        if (error is not null) return (null, error);

        var usuario = new Tblusuario
        {
            Correo = correo,
            Nombre = dto.Nombre.Trim(),
            Rol = dto.Rol,
            Asesor = asesor,
            Activo = true
        };
        usuario.Clavehash = _hasher.HashPassword(usuario, dto.Clave);

        _db.Tblusuarios.Add(usuario);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(usuario.Codigo), null);
    }

    // (null, null) = el usuario no existe
    public async Task<(UsuarioDto? Usuario, string? Error)> ActualizarAsync(int codigo, UsuarioEditarDto dto, int usuarioActual)
    {
        var usuario = await _db.Tblusuarios.FindAsync(codigo);
        if (usuario is null) return (null, null);

        if (codigo == usuarioActual && !dto.Activo)
            return (null, "No puede desactivar su propio usuario.");

        var (asesor, error) = await ValidarRolAsync(dto.Rol, dto.Asesor, codigo);
        if (error is not null) return (null, error);

        usuario.Nombre = dto.Nombre.Trim();
        usuario.Rol = dto.Rol;
        usuario.Asesor = asesor;
        usuario.Activo = dto.Activo;
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }

    public async Task<(bool Ok, string? Error)> RestablecerClaveAsync(int codigo, RestablecerClaveDto dto)
    {
        var usuario = await _db.Tblusuarios.FindAsync(codigo);
        if (usuario is null) return (false, "El usuario no existe.");

        usuario.Clavehash = _hasher.HashPassword(usuario, dto.ClaveNueva);
        await _db.SaveChangesAsync();
        return (true, null);
    }
}