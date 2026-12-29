using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/correos")]
[Authorize]
public class CorreosController : ControllerBase
{
    // Solo estos roles pueden enviar notificaciones por correo
    private static readonly string[] RolesPermitidos = [Roles.Facturador, Roles.Administrador];

    private readonly CorreoService _correo;
    private readonly ComercialContext _db;

    public CorreosController(CorreoService correo, ComercialContext db)
    {
        _correo = correo;
        _db = db;
    }

    private bool RolPermitido()
    {
        var rol = User.Claims
            .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
            .Select(c => c.Value)
            .FirstOrDefault();
        return rol is not null && RolesPermitidos.Contains(rol);
    }

    // Lista de contactos activos + correo del asesor que montó la solicitud
    [HttpGet("opciones")]
    public async Task<IActionResult> Opciones([FromQuery] int? asesor, CancellationToken ct)
    {
        if (!RolPermitido())
            return StatusCode(StatusCodes.Status403Forbidden, new { error = "No tiene permiso para enviar correos." });

        var contactos = await _db.Database
            .SqlQueryRaw<ContactoCorreoDto>(
                "select codigo as \"Codigo\", nombre as \"Nombre\", correo as \"Correo\", area as \"Area\" " +
                "from tblcontactocorreo where activo order by nombre")
            .ToListAsync(ct);

        var resultado = new OpcionesCorreoDto { Contactos = contactos };

        if (asesor is int codigo && codigo > 0)
        {
            resultado.CorreoAsesor = await _db.Database
                .SqlQuery<string>($"select correo as \"Value\" from tblasesor where codigo = {codigo}")
                .FirstOrDefaultAsync(ct);
            resultado.NombreAsesor = await _db.Database
                .SqlQuery<string>($"select trim(nombres || ' ' || apellidos) as \"Value\" from tblasesor where codigo = {codigo}")
                .FirstOrDefaultAsync(ct);
        }

        return Ok(resultado);
    }

    [HttpPost("notificar")]
    public async Task<IActionResult> Notificar([FromBody] EnviarCorreoDto dto, CancellationToken ct)
    {
        if (!RolPermitido())
            return StatusCode(StatusCodes.Status403Forbidden, new { error = "No tiene permiso para enviar correos." });

        var quien = User.Identity?.Name ?? User.FindFirstValue(ClaimTypes.Name) ?? "un usuario";

        var error = await _correo.EnviarAsync(dto, quien, ct);
        if (error is not null) return BadRequest(new { error });

        return Ok(new RespuestaCorreoDto { Mensaje = "Correo enviado." });
    }
}
