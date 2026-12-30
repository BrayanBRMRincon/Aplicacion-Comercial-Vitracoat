using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

// Comentarios de gerencia en muestras y desarrollos. Se guardan aparte del resto del registro:
// Gerencia puede comentar sin tener permiso para modificar nada más.
[ApiController]
[Route("api")]
[Authorize]
public class ComentariosGerenciaController : ControllerBase
{
    private const int Maximo = 250;

    private readonly ComercialContext _db;

    public ComentariosGerenciaController(ComercialContext db) => _db = db;

    private IActionResult Error(int estado, string mensaje) => StatusCode(estado, new { error = mensaje });

    // ---------- Desarrollos (la muestra ya trae su comentario dentro de MuestraDto) ----------

    [HttpGet("desarrollos/{codigo:int}/comentario-gerencia")]
    public async Task<IActionResult> LeerDesarrollo(int codigo, CancellationToken ct)
    {
        var filas = await _db.Database
            .SqlQuery<string>($"select coalesce(comentariosgerencia, '') as \"Value\" from tbldesarrollo where codigo = {codigo}")
            .ToListAsync(ct);
        if (filas.Count == 0) return Error(404, "No se encontró el desarrollo.");

        return Ok(new ComentarioGerenciaDto { Comentario = filas[0] });
    }

    [HttpPut("desarrollos/{codigo:int}/comentario-gerencia")]
    public async Task<IActionResult> ComentarDesarrollo(int codigo, [FromBody] ComentarioGerenciaDto dto, CancellationToken ct)
    {
        if (!User.Tiene("desarrollos.comentar")) return Error(403, "No tiene permiso para comentar desarrollos.");

        var texto = Limpiar(dto.Comentario);
        if ((texto?.Length ?? 0) > Maximo) return Error(400, $"El comentario supera {Maximo} caracteres.");

        var filas = await _db.Database
            .ExecuteSqlAsync($"update tbldesarrollo set comentariosgerencia = {texto} where codigo = {codigo}", ct);
        return filas == 0 ? Error(404, "No se encontró el desarrollo.") : Ok(new ComentarioGerenciaDto { Comentario = texto });
    }

    // ---------- Muestras ----------

    [HttpPut("muestras/{codigo:int}/comentario-gerencia")]
    public async Task<IActionResult> ComentarMuestra(int codigo, [FromBody] ComentarioGerenciaDto dto, CancellationToken ct)
    {
        if (!User.Tiene("muestras.comentar")) return Error(403, "No tiene permiso para comentar muestras.");

        var texto = Limpiar(dto.Comentario);
        if ((texto?.Length ?? 0) > Maximo) return Error(400, $"El comentario supera {Maximo} caracteres.");

        var filas = await _db.Database
            .ExecuteSqlAsync($"update tblmuestra set comentariosgerencia = {texto} where codigo = {codigo}", ct);
        return filas == 0 ? Error(404, "No se encontró la muestra.") : Ok(new ComentarioGerenciaDto { Comentario = texto });
    }

    private static string? Limpiar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
