using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartamentosController : ControllerBase
{
    private readonly IDepartamentoService _servicio;
    public DepartamentosController(IDepartamentoService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<DepartamentoDto>>> Get([FromQuery] string? pais)
        => await _servicio.ListarAsync(pais);

    [HttpGet("{codigo}")]
    public async Task<ActionResult<DepartamentoDto>> GetPorCodigo(string codigo)
    {
        var departamento = await _servicio.ObtenerAsync(codigo);
        if (departamento is null) return NotFound();
        return departamento;
    }

    [HttpPost]
    public async Task<ActionResult<DepartamentoDto>> Post(DepartamentoCrearDto dto)
    {
        var (departamento, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = departamento!.Codigo }, departamento);
    }

    [HttpPut("{codigo}")]
    public async Task<ActionResult<DepartamentoDto>> Put(string codigo, DepartamentoEditarDto dto)
    {
        var (departamento, error) = await _servicio.ActualizarAsync(codigo, dto);
        if (error is not null) return BadRequest(new { error });
        if (departamento is null) return NotFound();
        return departamento;
    }
}