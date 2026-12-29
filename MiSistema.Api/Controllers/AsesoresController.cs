using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsesoresController : ControllerBase
{
    private readonly IAsesorService _servicio;
    public AsesoresController(IAsesorService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<AsesorDto>>> Get()
        => await _servicio.ListarAsync();

    [HttpGet("{codigo:int}")]
    public async Task<ActionResult<AsesorDto>> GetPorCodigo(int codigo)
    {
        var asesor = await _servicio.ObtenerAsync(codigo);
        if (asesor is null) return NotFound();
        return asesor;
    }

    [HttpPost]
    public async Task<ActionResult<AsesorDto>> Post(AsesorCrearDto dto)
    {
        var (asesor, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = asesor!.Codigo }, asesor);
    }

    [HttpPut("{codigo:int}")]
    public async Task<ActionResult<AsesorDto>> Put(int codigo, AsesorCrearDto dto)
    {
        var (asesor, error) = await _servicio.ActualizarAsync(codigo, dto);
        if (error is not null) return BadRequest(new { error });
        if (asesor is null) return NotFound();
        return asesor;
    }
}