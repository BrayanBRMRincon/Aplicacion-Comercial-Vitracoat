using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DesarrollosController : ControllerBase
{
    private readonly IDesarrolloService _servicio;
    public DesarrollosController(IDesarrolloService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<DesarrolloDto>>> Get(
        [FromQuery] int? asesor, [FromQuery] int? cliente, [FromQuery] int? estado)
        => await _servicio.ListarAsync(asesor, cliente, estado);

    [HttpGet("{codigo:int}")]
    public async Task<ActionResult<DesarrolloDto>> GetPorCodigo(int codigo)
    {
        var desarrollo = await _servicio.ObtenerAsync(codigo);
        if (desarrollo is null) return NotFound();
        return desarrollo;
    }

    [HttpPost]
    public async Task<ActionResult<DesarrolloDto>> Post(DesarrolloCrearDto dto)
    {
        var (desarrollo, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = desarrollo!.Codigo }, desarrollo);
    }

    [HttpPut("{codigo:int}")]
    public async Task<ActionResult<DesarrolloDto>> Put(int codigo, DesarrolloEditarDto dto)
    {
        var (desarrollo, error) = await _servicio.ActualizarAsync(codigo, dto);
        if (error is not null) return BadRequest(new { error });
        if (desarrollo is null) return NotFound();
        return desarrollo;
    }
}