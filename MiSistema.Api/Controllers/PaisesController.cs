using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaisesController : ControllerBase
{
    private readonly IPaisService _servicio;
    public PaisesController(IPaisService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<PaisDto>>> Get()
        => await _servicio.ListarAsync();

    [HttpGet("{codigo}")]
    public async Task<ActionResult<PaisDto>> GetPorCodigo(string codigo)
    {
        var pais = await _servicio.ObtenerAsync(codigo.ToUpper());
        if (pais is null) return NotFound();
        return pais;
    }

    [HttpPost]
    public async Task<ActionResult<PaisDto>> Post(PaisDto dto)
    {
        var (pais, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = pais!.Codigo }, pais);
    }

    [HttpPut("{codigo}")]
    public async Task<ActionResult<PaisDto>> Put(string codigo, PaisEditarDto dto)
    {
        var (pais, error) = await _servicio.ActualizarAsync(codigo.ToUpper(), dto);
        if (error is not null) return BadRequest(new { error });
        if (pais is null) return NotFound();
        return pais;
    }
}