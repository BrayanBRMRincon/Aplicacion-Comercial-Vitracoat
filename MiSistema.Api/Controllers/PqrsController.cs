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
    private readonly PqrsService _servicio;

    public PqrsController(PqrsService servicio) => _servicio = servicio;

    // Con este permiso se ven las PQRS de todas las áreas (Gerencia solo las ve y las comenta)
    private bool VeTodo => User.Tiene(PermisoDto.PqrsVerTodas);

    // Con este otro se responden y cierran las de todas las áreas (Administrador)
    private bool ResponderTodas => User.Tiene("pqrs.responder_todas");

    [HttpGet("opciones")]
    public async Task<IActionResult> Opciones(CancellationToken ct) => Ok(await _servicio.OpcionesAsync(ct));

    // vista=mias (por defecto): las que montó el usuario o las de su asesor
    // vista=recibidas: las de las áreas que atiende (con "ver todas", todas)
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? vista, CancellationToken ct)
    {
        var asesor = await _servicio.AsesorDeUsuarioAsync(User.UsuarioId(), ct);
        var v = vista == "recibidas" ? "recibidas" : "mias";
        return Ok(await _servicio.ListarAsync(v, VeTodo, ResponderTodas, User.UsuarioId(), asesor, ct));
    }

    [HttpGet("{codigo:int}")]
    public async Task<IActionResult> Obtener(int codigo, CancellationToken ct)
    {
        var asesor = await _servicio.AsesorDeUsuarioAsync(User.UsuarioId(), ct);
        var fila = await _servicio.ObtenerAsync(codigo, VeTodo, ResponderTodas, User.UsuarioId(), asesor, ct);
        return fila is null ? NotFound(new { error = "No se encontró la PQRS." }) : Ok(fila);
    }

    [HttpGet("{codigo:int}/adjunto")]
    public async Task<IActionResult> Adjunto(int codigo, CancellationToken ct)
    {
        var asesor = await _servicio.AsesorDeUsuarioAsync(User.UsuarioId(), ct);
        var archivo = await _servicio.ObtenerAdjuntoAsync(codigo, VeTodo, User.UsuarioId(), asesor, ct);
        return archivo is null ? NotFound(new { error = "No se encontró el adjunto." }) : Ok(archivo);
    }

    [HttpPost]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> Crear([FromBody] PqrsCrearDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PermisoDto.PqrsCrear))
            return StatusCode(StatusCodes.Status403Forbidden, new { error = "No tiene permiso para montar PQRS." });

        var (codigo, error) = await _servicio.CrearAsync(dto, VeTodo, User.UsuarioId(), User.NombreUsuario(), ct);
        if (error is not null) return BadRequest(new { error });

        return Ok(new PqrsDto { Codigo = codigo!.Value });
    }

    // El área encargada (o quien puede responder todas) responde y abre o cierra; el servicio verifica el área
    [HttpPut("{codigo:int}/respuesta")]
    public async Task<IActionResult> Responder(int codigo, [FromBody] PqrsRespuestaDto dto, CancellationToken ct)
    {
        if (!User.TieneAlguno(PermisoDto.PqrsRecibir, "pqrs.responder_todas"))
            return StatusCode(StatusCodes.Status403Forbidden, new { error = "No tiene permiso para responder PQRS." });

        var error = await _servicio.ResponderAsync(codigo, dto, ResponderTodas, User.UsuarioId(), User.NombreUsuario(), ct);
        if (error is not null) return BadRequest(new { error });
        return Ok(dto);
    }

    // Gerencia comenta las PQRS de todas las áreas
    [HttpPut("{codigo:int}/comentario-gerencia")]
    public async Task<IActionResult> ComentarGerencia(int codigo, [FromBody] PqrsComentarioDto dto, CancellationToken ct)
    {
        if (!User.Tiene("pqrs.comentar") || !VeTodo)
            return StatusCode(StatusCodes.Status403Forbidden, new { error = "No tiene permiso para comentar PQRS." });

        var error = await _servicio.ComentarGerenciaAsync(codigo, dto.Comentario, ct);
        if (error is not null) return BadRequest(new { error });
        return Ok(dto);
    }
}