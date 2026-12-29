using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/asesorias-tecnicas")]
[Authorize]
public class AsesoriasTecnicasController : ControllerBase
{
    private static readonly string[] Lectura = [Roles.Asesor, Roles.AsesorTecnico, Roles.Administrador, Roles.Gerencia];
    private static readonly string[] Escritura = [Roles.AsesorTecnico, Roles.Administrador];

    private readonly AsesoriaTecnicaService _servicio;

    public AsesoriasTecnicasController(AsesoriaTecnicaService servicio) => _servicio = servicio;

    private string? Rol => User.Claims
        .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
        .Select(c => c.Value)
        .FirstOrDefault();

    private int? UsuarioId =>
        int.TryParse(User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    private IActionResult SinPermiso() =>
        StatusCode(StatusCodes.Status403Forbidden, new { error = "No tiene permiso para esta opción." });

    // Qué informes puede ver quien consulta:
    //  - Asesor: los de sus propios clientes (asesor = el suyo)
    //  - Asesor técnico: los que él montó
    //  - Administrador y Gerencia: todos
    private async Task<(int? Asesor, int? Usuario)> AlcanceAsync(CancellationToken ct)
    {
        if (Rol == Roles.Asesor)
            return (await _servicio.AsesorDeUsuarioAsync(UsuarioId, ct) ?? -1, null);
        if (Rol == Roles.AsesorTecnico)
            return (null, UsuarioId ?? -1);
        return (null, null);
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (Rol is null || !Lectura.Contains(Rol)) return SinPermiso();
        var (asesor, usuario) = await AlcanceAsync(ct);
        return Ok(await _servicio.ListarAsync(asesor, usuario, ct));
    }

    [HttpGet("{codigo:int}")]
    public async Task<IActionResult> Obtener(int codigo, CancellationToken ct)
    {
        if (Rol is null || !Lectura.Contains(Rol)) return SinPermiso();
        var (asesor, usuario) = await AlcanceAsync(ct);
        var fila = await _servicio.ObtenerAsync(codigo, asesor, usuario, ct);
        return fila is null ? NotFound(new { error = "No se encontró el informe." }) : Ok(fila);
    }

    [HttpGet("{codigo:int}/informe")]
    public async Task<IActionResult> Informe(int codigo, CancellationToken ct)
    {
        if (Rol is null || !Lectura.Contains(Rol)) return SinPermiso();
        var (asesor, usuario) = await AlcanceAsync(ct);
        var archivo = await _servicio.ObtenerInformeAsync(codigo, asesor, usuario, ct);
        return archivo is null ? NotFound(new { error = "No se encontró el informe en PDF." }) : Ok(archivo);
    }

    // El asesor comercial y gerencia (o el administrador) dejan su comentario sobre un informe guardado
    [HttpPut("{codigo:int}/comentario")]
    public async Task<IActionResult> Comentar(int codigo, [FromBody] ComentarioAsesoriaDto dto, CancellationToken ct)
    {
        string campo;
        int? asesor = null;

        if (Rol == Roles.Asesor)
        {
            campo = "asesor";
            asesor = await _servicio.AsesorDeUsuarioAsync(UsuarioId, ct) ?? -1; // solo en informes de sus clientes
        }
        else if (Rol == Roles.Gerencia || Rol == Roles.Administrador)
        {
            campo = "gerencia";
        }
        else
        {
            return SinPermiso();
        }

        var error = await _servicio.ComentarAsync(codigo, campo, dto.Comentario, asesor, ct);
        if (error is not null) return BadRequest(new { error });
        return Ok(dto);
    }

    [HttpPost]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> Crear([FromBody] AsesoriaTecnicaCrearDto dto, CancellationToken ct)
    {
        if (Rol is null || !Escritura.Contains(Rol)) return SinPermiso();

        var nombre = User.Identity?.Name ?? User.FindFirstValue("name") ?? "";
        var (codigo, error) = await _servicio.CrearAsync(dto, UsuarioId, nombre, ct);
        if (error is not null) return BadRequest(new { error });

        return Ok(new AsesoriaTecnicaDto { Codigo = codigo!.Value });
    }
}
