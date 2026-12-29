using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Administrador)]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _servicio;
    public UsuariosController(IUsuarioService servicio) => _servicio = servicio;

    private int UsuarioActual => int.Parse(User.FindFirst("sub")!.Value);

    [HttpGet]
    public async Task<ActionResult<List<UsuarioDto>>> Get() => await _servicio.ListarAsync();

    [HttpGet("roles")]
    public async Task<ActionResult<List<CatalogoDto>>> GetRoles() => await _servicio.ListarRolesAsync();

    [HttpGet("{codigo:int}")]
    public async Task<ActionResult<UsuarioDto>> GetPorCodigo(int codigo)
    {
        var usuario = await _servicio.ObtenerAsync(codigo);
        if (usuario is null) return NotFound();
        return usuario;
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioDto>> Post(UsuarioCrearDto dto)
    {
        var (usuario, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = usuario!.Codigo }, usuario);
    }

    [HttpPut("{codigo:int}")]
    public async Task<ActionResult<UsuarioDto>> Put(int codigo, UsuarioEditarDto dto)
    {
        var (usuario, error) = await _servicio.ActualizarAsync(codigo, dto, UsuarioActual);
        if (error is not null) return BadRequest(new { error });
        if (usuario is null) return NotFound();
        return usuario;
    }

    [HttpPut("{codigo:int}/clave")]
    public async Task<IActionResult> RestablecerClave(int codigo, RestablecerClaveDto dto)
    {
        var (ok, error) = await _servicio.RestablecerClaveAsync(codigo, dto);
        if (!ok) return BadRequest(new { error });
        return NoContent();
    }
}