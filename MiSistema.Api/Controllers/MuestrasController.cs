using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MuestrasController : ControllerBase
{
    private readonly IMuestraService _servicio;
    public MuestrasController(IMuestraService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<MuestraDto>>> Get(
        [FromQuery] int? asesor, [FromQuery] int? cliente, [FromQuery] int? estado)
        => await _servicio.ListarAsync(asesor, cliente, estado);

    [HttpGet("estados")]
    public async Task<ActionResult<List<EstadoMuestraDto>>> GetEstados()
        => await _servicio.ListarEstadosAsync();

    [HttpGet("{codigo:int}")]
    public async Task<ActionResult<MuestraDto>> GetPorCodigo(int codigo)
    {
        var muestra = await _servicio.ObtenerAsync(codigo);
        if (muestra is null) return NotFound();
        return muestra;
    }

    [HttpPost]
    public async Task<ActionResult<MuestraDto>> Post(MuestraCrearDto dto)
    {
        var (muestra, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = muestra!.Codigo }, muestra);
    }

    [HttpPut("{codigo:int}")]
    public async Task<ActionResult<MuestraDto>> Put(int codigo, MuestraEditarDto dto)
    {
        var (muestra, error) = await _servicio.ActualizarAsync(codigo, dto);
        if (error is not null) return BadRequest(new { error });
        if (muestra is null) return NotFound();
        return muestra;
    }
}