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
    private readonly AsesoriaTecnicaService _servicio;

    public AsesoriasTecnicasController(AsesoriaTecnicaService servicio) => _servicio = servicio;

    private int? UsuarioId => User.UsuarioId();

    private bool VeTodas => User.Tiene(PermisoDto.AsesoriasVerTodas);

    private bool PuedeVer =>
        User.TieneAlguno(PermisoDto.AsesoriasVerTodas, PermisoDto.AsesoriasVerPropias, PermisoDto.AsesoriasCrear);

    private IActionResult SinPermiso() =>
        StatusCode(StatusCodes.Status403Forbidden, new { error = "No tiene permiso para esta opción." });

    // Qué informes puede ver quien consulta:
    //  - con "ver todas": todos
    //  - si no: los de sus clientes (su asesor) y los que él montó
    private async Task<(int? Asesor, int? Usuario)> AlcanceAsync(CancellationToken ct)
    {
        if (VeTodas) return (null, null);
        var asesor = await _servicio.AsesorDeUsuarioAsync(UsuarioId, ct) ?? -1;
        return (asesor, UsuarioId ?? -1);
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!PuedeVer) return SinPermiso();
        var (asesor, usuario) = await AlcanceAsync(ct);
        return Ok(await _servicio.ListarAsync(asesor, usuario, ct));
    }

    [HttpGet("{codigo:int}")]
    public async Task<IActionResult> Obtener(int codigo, CancellationToken ct)
    {
        if (!PuedeVer) return SinPermiso();
        var (asesor, usuario) = await AlcanceAsync(ct);
        var fila = await _servicio.ObtenerAsync(codigo, asesor, usuario, ct);
        return fila is null ? NotFound(new { error = "No se encontró el informe." }) : Ok(fila);
    }

    [HttpGet("{codigo:int}/informe")]
    public async Task<IActionResult> Informe(int codigo, CancellationToken ct)
    {
        if (!PuedeVer) return SinPermiso();
        var (asesor, usuario) = await AlcanceAsync(ct);
        var archivo = await _servicio.ObtenerInformeAsync(codigo, asesor, usuario, ct);
        return archivo is null ? NotFound(new { error = "No se encontró el informe en PDF." }) : Ok(archivo);
    }

    // Quien ve todas las asesorías (Gerencia, Administrador) comenta como "gerencia";
    // el asesor comenta como "asesor" y solo en informes de sus clientes
    [HttpPut("{codigo:int}/comentario")]
    public async Task<IActionResult> Comentar(int codigo, [FromBody] ComentarioAsesoriaDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PermisoDto.AsesoriasComentar)) return SinPermiso();

        string campo;
        int? asesor = null;

        if (VeTodas)
        {
            campo = "gerencia";
        }
        else
        {
            campo = "asesor";
            asesor = await _servicio.AsesorDeUsuarioAsync(UsuarioId, ct) ?? -1;
        }

        var error = await _servicio.ComentarAsync(codigo, campo, dto.Comentario, asesor, ct);
        if (error is not null) return BadRequest(new { error });
        return Ok(dto);
    }

    [HttpPost]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> Crear([FromBody] AsesoriaTecnicaCrearDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PermisoDto.AsesoriasCrear)) return SinPermiso();

        var (codigo, error) = await _servicio.CrearAsync(dto, UsuarioId, User.NombreUsuario(), ct);
        if (error is not null) return BadRequest(new { error });

        return Ok(new AsesoriaTecnicaDto { Codigo = codigo!.Value });
    }
}
