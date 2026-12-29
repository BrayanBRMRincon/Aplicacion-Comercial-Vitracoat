using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CiudadesController : ControllerBase
{
    private readonly ICiudadService _servicio;
    public CiudadesController(ICiudadService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<CiudadDto>>> Get([FromQuery] string? departamento, [FromQuery] string? buscar)
        => await _servicio.ListarAsync(departamento, buscar);

    [HttpGet("{codigo}")]
    public async Task<ActionResult<CiudadDto>> GetPorCodigo(string codigo)
    {
        var ciudad = await _servicio.ObtenerAsync(codigo);
        if (ciudad is null) return NotFound();
        return ciudad;
    }

    [HttpPost]
    public async Task<ActionResult<CiudadDto>> Post(CiudadCrearDto dto)
    {
        var (ciudad, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = ciudad!.Codigo }, ciudad);
    }

    [HttpPut("{codigo}")]
    public async Task<ActionResult<CiudadDto>> Put(string codigo, CiudadEditarDto dto)
    {
        var (ciudad, error) = await _servicio.ActualizarAsync(codigo, dto);
        if (error is not null) return BadRequest(new { error });
        if (ciudad is null) return NotFound();
        return ciudad;
    }
}