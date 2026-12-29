using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IAuthService
{
    Task<SesionDto?> LoginAsync(LoginDto dto);
    Task<(bool Ok, string? Error)> CambiarClaveAsync(int usuario, CambiarClaveDto dto);
}

public class AuthService : IAuthService
{
    private readonly ComercialContext _db;
    private readonly IPasswordHasher<Tblusuario> _hasher;
    private readonly IConfiguration _config;

    public AuthService(ComercialContext db, IPasswordHasher<Tblusuario> hasher, IConfiguration config)
    {
        _db = db;
        _hasher = hasher;
        _config = config;
    }

    // null = correo o clave incorrectos (no se dice cuál, a propósito)
    public async Task<SesionDto?> LoginAsync(LoginDto dto)
    {
        var correo = dto.Correo.Trim().ToLower();
        var usuario = await _db.Tblusuarios
            .Include(u => u.RolNavigation)
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == correo && u.Activo);
        if (usuario is null) return null;

        var resultado = _hasher.VerifyHashedPassword(usuario, usuario.Clavehash, dto.Clave);
        if (resultado == PasswordVerificationResult.Failed) return null;

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.Clavehash = _hasher.HashPassword(usuario, dto.Clave);
            await _db.SaveChangesAsync();
        }

        return CrearSesion(usuario);
    }

    public async Task<(bool Ok, string? Error)> CambiarClaveAsync(int codigo, CambiarClaveDto dto)
    {
        var usuario = await _db.Tblusuarios.FindAsync(codigo);
        if (usuario is null) return (false, "El usuario no existe.");

        if (_hasher.VerifyHashedPassword(usuario, usuario.Clavehash, dto.ClaveActual) == PasswordVerificationResult.Failed)
            return (false, "La clave actual no es correcta.");

        usuario.Clavehash = _hasher.HashPassword(usuario, dto.ClaveNueva);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    private SesionDto CrearSesion(Tblusuario u)
    {
        var minutos = _config.GetValue("Jwt:MinutosExpira", 480);
        var expira = DateTime.UtcNow.AddMinutes(minutos);

        var claims = new List<Claim>
        {
            new("sub", u.Codigo.ToString()),
            new("name", u.Nombre),
            new("email", u.Correo),
            new("role", u.RolNavigation.Nombre)
        };
        if (u.Asesor.HasValue)
            claims.Add(new Claim("asesor", u.Asesor.Value.ToString()));

        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expira,
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256)
        };

        return new SesionDto
        {
            Token = new JsonWebTokenHandler().CreateToken(descriptor),
            Expira = expira,
            Codigo = u.Codigo,
            Nombre = u.Nombre,
            Correo = u.Correo,
            Rol = u.RolNavigation.Nombre,
            Asesor = u.Asesor
        };
    }
}