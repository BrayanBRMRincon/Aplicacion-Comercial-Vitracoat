using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

// Administración: usuarios (con varios roles), roles (matriz de permisos) y asesores.
// Cada grupo exige su propio permiso; los permisos viajan en el token.
[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private const string PUsuarios = "admin.usuarios";
    private const string PAsesores = "admin.asesores";
    private const string PRoles = "admin.roles";

    private readonly AdministracionService _servicio;

    public AdminController(AdministracionService servicio) => _servicio = servicio;

    private IActionResult Prohibido(string accion) => StatusCode(403, new { error = $"No tiene permiso para {accion}." });

    private IActionResult Responder<T>((T? Datos, string? Error, int Estado) r) =>
        r.Error is not null ? StatusCode(r.Estado, new { error = r.Error }) : Ok(r.Datos);

    // ---------------- Usuarios ----------------

    // Roles activos y asesores, para los selectores (también los necesita quien administra roles o asesores)
    [HttpGet("opciones")]
    public async Task<IActionResult> Opciones(CancellationToken ct)
    {
        if (!User.TieneAlguno(PUsuarios, PAsesores, PRoles)) return Prohibido("ver estas opciones");
        return Ok(await _servicio.OpcionesAsync(ct));
    }

    [HttpGet("usuarios")]
    public async Task<IActionResult> Usuarios(CancellationToken ct)
    {
        if (!User.Tiene(PUsuarios)) return Prohibido("administrar usuarios");
        return Ok(await _servicio.UsuariosAsync(ct));
    }

    [HttpPost("usuarios")]
    public async Task<IActionResult> CrearUsuario([FromBody] AdminUsuarioGuardarDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PUsuarios)) return Prohibido("administrar usuarios");
        return Responder(await _servicio.CrearUsuarioAsync(dto, ct));
    }

    [HttpPut("usuarios/{codigo:int}")]
    public async Task<IActionResult> EditarUsuario(int codigo, [FromBody] AdminUsuarioGuardarDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PUsuarios)) return Prohibido("administrar usuarios");
        return Responder(await _servicio.EditarUsuarioAsync(codigo, dto, User.UsuarioId(), ct));
    }

    [HttpPut("usuarios/{codigo:int}/clave")]
    public async Task<IActionResult> ReiniciarClave(int codigo, [FromBody] AdminClaveDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PUsuarios)) return Prohibido("administrar usuarios");
        return Responder(await _servicio.ReiniciarClaveAsync(codigo, dto, ct));
    }

    // ---------------- Roles ----------------

    [HttpGet("roles")]
    public async Task<IActionResult> Roles(CancellationToken ct)
    {
        if (!User.Tiene(PRoles)) return Prohibido("administrar roles");
        return Ok(await _servicio.RolesAsync(ct));
    }

    [HttpGet("roles/permisos")]
    public async Task<IActionResult> Permisos(CancellationToken ct)
    {
        if (!User.Tiene(PRoles)) return Prohibido("administrar roles");
        return Ok(await _servicio.PermisosAsync(ct));
    }

    [HttpGet("roles/{codigo:int}")]
    public async Task<IActionResult> Rol(int codigo, CancellationToken ct)
    {
        if (!User.Tiene(PRoles)) return Prohibido("administrar roles");
        return Responder(await _servicio.RolAsync(codigo, ct));
    }

    [HttpPost("roles")]
    public async Task<IActionResult> CrearRol([FromBody] AdminRolGuardarDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PRoles)) return Prohibido("administrar roles");
        return Responder(await _servicio.CrearRolAsync(dto, ct));
    }

    [HttpPut("roles/{codigo:int}")]
    public async Task<IActionResult> EditarRol(int codigo, [FromBody] AdminRolGuardarDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PRoles)) return Prohibido("administrar roles");
        return Responder(await _servicio.EditarRolAsync(codigo, dto, ct));
    }

    // POST y no DELETE: así lo llama el ApiClient de la aplicación web
    [HttpPost("roles/{codigo:int}/eliminar")]
    public async Task<IActionResult> EliminarRol(int codigo, CancellationToken ct)
    {
        if (!User.Tiene(PRoles)) return Prohibido("administrar roles");
        return Responder(await _servicio.EliminarRolAsync(codigo, ct));
    }

    // ---------------- Asesores ----------------

    [HttpGet("asesores")]
    public async Task<IActionResult> Asesores(CancellationToken ct)
    {
        if (!User.Tiene(PAsesores)) return Prohibido("administrar asesores");
        return Ok(await _servicio.AsesoresAsync(ct));
    }

    [HttpPost("asesores")]
    public async Task<IActionResult> CrearAsesor([FromBody] AdminAsesorGuardarDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PAsesores)) return Prohibido("administrar asesores");
        return Responder(await _servicio.CrearAsesorAsync(dto, ct));
    }

    [HttpPut("asesores/{codigo:int}")]
    public async Task<IActionResult> EditarAsesor(int codigo, [FromBody] AdminAsesorGuardarDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PAsesores)) return Prohibido("administrar asesores");
        return Responder(await _servicio.EditarAsesorAsync(codigo, dto, ct));
    }
}
