using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _servicio;
    public AuthController(IAuthService servicio) => _servicio = servicio;

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<SesionDto>> Login(LoginDto dto)
    {
        var sesion = await _servicio.LoginAsync(dto);
        if (sesion is null) return Unauthorized(new { error = "Correo o clave incorrectos." });
        return sesion;
    }

    // Datos del usuario que tiene la sesión abierta
    [HttpGet("me")]
    public ActionResult<object> Me() => new
    {
        codigo = int.Parse(User.FindFirst("sub")!.Value),
        nombre = User.FindFirst("name")?.Value,
        correo = User.FindFirst("email")?.Value,
        rol = User.FindFirst("role")?.Value,
        asesor = User.FindFirst("asesor")?.Value
    };

    [HttpPost("cambiar-clave")]
    public async Task<IActionResult> CambiarClave(CambiarClaveDto dto)
    {
        var codigo = int.Parse(User.FindFirst("sub")!.Value);
        var (ok, error) = await _servicio.CambiarClaveAsync(codigo, dto);
        if (!ok) return BadRequest(new { error });
        return NoContent();
    }
}