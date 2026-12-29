using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/pqrs")]
[Authorize]
public class PqrsController : ControllerBase
{
    // Quienes pueden montar una PQRS
    private static readonly string[] Creadores =
        [Roles.Asesor, Roles.AsesorTecnico, Roles.Administrador, Roles.Facturador];

    private readonly PqrsService _servicio;

    public PqrsController(PqrsService servicio) => _servicio = servicio;

    private string? Rol => User.Claims
        .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
        .Select(c => c.Value)
        .FirstOrDefault();

    private int? UsuarioId =>
        int.TryParse(User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    private string NombreUsuario => User.Identity?.Name ?? User.FindFirstValue("name") ?? "";

    [HttpGet("opciones")]
    public async Task<IActionResult> Opciones(CancellationToken ct) => Ok(await _servicio.OpcionesAsync(ct));

    // vista=mias (por defecto): las que montó el usuario o las de su asesor
    // vista=recibidas: las de las áreas que atiende (Administrador y Gerencia, todas)
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? vista, CancellationToken ct)
    {
        var asesor = await _servicio.AsesorDeUsuarioAsync(UsuarioId, ct);
        var v = vista == "recibidas" ? "recibidas" : "mias";
        return Ok(await _servicio.ListarAsync(v, Rol, UsuarioId, asesor, ct));
    }

    [HttpGet("{codigo:int}")]
    public async Task<IActionResult> Obtener(int codigo, CancellationToken ct)
    {
        var asesor = await _servicio.AsesorDeUsuarioAsync(UsuarioId, ct);
        var fila = await _servicio.ObtenerAsync(codigo, Rol, UsuarioId, asesor, ct);
        return fila is null ? NotFound(new { error = "No se encontró la PQRS." }) : Ok(fila);
    }

    [HttpGet("{codigo:int}/adjunto")]
    public async Task<IActionResult> Adjunto(int codigo, CancellationToken ct)
    {
        var asesor = await _servicio.AsesorDeUsuarioAsync(UsuarioId, ct);
        var archivo = await _servicio.ObtenerAdjuntoAsync(codigo, Rol, UsuarioId, asesor, ct);
        return archivo is null ? NotFound(new { error = "No se encontró el adjunto." }) : Ok(archivo);
    }

    [HttpPost]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> Crear([FromBody] PqrsCrearDto dto, CancellationToken ct)
    {
        if (Rol is null || !Creadores.Contains(Rol))
            return StatusCode(StatusCodes.Status403Forbidden, new { error = "No tiene permiso para montar PQRS." });

        var (codigo, error) = await _servicio.CrearAsync(dto, Rol, UsuarioId, NombreUsuario, ct);
        if (error is not null) return BadRequest(new { error });

        return Ok(new PqrsDto { Codigo = codigo!.Value });
    }

    [HttpPut("{codigo:int}/respuesta")]
    public async Task<IActionResult> Responder(int codigo, [FromBody] PqrsRespuestaDto dto, CancellationToken ct)
    {
        var error = await _servicio.ResponderAsync(codigo, dto, Rol, UsuarioId, NombreUsuario, ct);
        if (error is not null) return BadRequest(new { error });
        return Ok(dto);
    }
}