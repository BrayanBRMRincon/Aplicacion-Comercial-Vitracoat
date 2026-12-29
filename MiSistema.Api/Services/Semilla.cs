using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public static class Semilla
{
    // Crea el primer administrador si todavía no hay usuarios
    public static async Task EjecutarAsync(IServiceProvider servicios, IConfiguration config)
    {
        var db = servicios.GetRequiredService<ComercialContext>();
        if (await db.Tblusuarios.AnyAsync()) return;

        var correo = config["Seed:CorreoAdmin"];
        var clave = config["Seed:ClaveAdmin"];
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(clave)) return;

        var rol = await db.Tblrols.FirstOrDefaultAsync(r => r.Nombre == Roles.Administrador);
        if (rol is null) return;

        var hasher = servicios.GetRequiredService<IPasswordHasher<Tblusuario>>();
        var admin = new Tblusuario
        {
            Correo = correo.Trim(),
            Nombre = "Administrador",
            Rol = rol.Codigo,
            Activo = true
        };
        admin.Clavehash = hasher.HashPassword(admin, clave);

        db.Tblusuarios.Add(admin);
        await db.SaveChangesAsync();
    }
}