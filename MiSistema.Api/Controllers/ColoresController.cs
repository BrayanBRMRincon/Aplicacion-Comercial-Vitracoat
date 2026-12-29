using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ColoresController : ControllerBase
{
    private readonly IColorService _servicio;
    public ColoresController(IColorService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<ColorDto>>> Get()
        => await _servicio.ListarAsync();

    [HttpGet("{codigo}")]
    public async Task<ActionResult<ColorDto>> GetPorCodigo(string codigo)
    {
        var color = await _servicio.ObtenerAsync(codigo);
        if (color is null) return NotFound();
        return color;
    }

    [HttpPost]
    public async Task<ActionResult<ColorDto>> Post(ColorDto dto)
    {
        var (color, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = color!.Codigo }, color);
    }

    [HttpPut("{codigo}")]
    public async Task<ActionResult<ColorDto>> Put(string codigo, ColorEditarDto dto)
    {
        var color = await _servicio.ActualizarAsync(codigo, dto);
        if (color is null) return NotFound();
        return color;
    }
}