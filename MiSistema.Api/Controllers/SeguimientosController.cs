using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class SeguimientosController : ControllerBase
{
    private readonly SeguimientoService _servicio;

    public SeguimientosController(SeguimientoService servicio) => _servicio = servicio;

    // Con "ver todos" se consultan los clientes de todos los asesores; si no, solo los del propio asesor
    private bool VeTodo => User.Tiene(PermisoDto.SeguimientoVerTodos);

    private IActionResult Error(int estado, string mensaje) => StatusCode(estado, new { error = mensaje });

    [HttpGet("seguimientos/categorias")]
    public async Task<IActionResult> Categorias(CancellationToken ct) => Ok(await _servicio.CategoriasAsync(ct));

    [HttpGet("clientes/{cliente:int}/seguimientos")]
    public async Task<IActionResult> Listar(int cliente, CancellationToken ct)
    {
        if (!User.TieneAlguno(PermisoDto.SeguimientoVerPropios, PermisoDto.SeguimientoVerTodos))
            return Error(403, "No tiene permiso para ver el seguimiento.");

        var (lista, error, estado) = await _servicio.ListarAsync(cliente, VeTodo, User.UsuarioId(), ct);
        return error is not null ? Error(estado, error) : Ok(lista);
    }

    [HttpPost("clientes/{cliente:int}/seguimientos")]
    public async Task<IActionResult> Crear(int cliente, [FromBody] SeguimientoCrearDto dto, CancellationToken ct)
    {
        if (!User.Tiene(PermisoDto.SeguimientoCrear)) return Error(403, "No tiene permiso para registrar seguimientos.");

        var (codigo, error, estado) = await _servicio.CrearAsync(cliente, dto, VeTodo, User.UsuarioId(), User.NombreUsuario(), ct);
        return error is not null ? Error(estado, error) : Ok(new SeguimientoClienteDto { Codigo = codigo!.Value, Cliente = cliente });
    }
}
