using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _servicio;
    public ClientesController(IClienteService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<ClienteDto>>> Get([FromQuery] int? asesor)
        => await _servicio.ListarAsync(asesor);

    [HttpGet("{codigo:int}")]
    public async Task<ActionResult<ClienteDto>> GetPorCodigo(int codigo)
    {
        var cliente = await _servicio.ObtenerAsync(codigo);
        if (cliente is null) return NotFound();
        return cliente;
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Post(ClienteCrearDto dto)
    {
        var (cliente, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = cliente!.Codigo }, cliente);
    }

    [HttpPut("{codigo:int}")]
    public async Task<ActionResult<ClienteDto>> Put(int codigo, ClienteCrearDto dto)
    {
        var (cliente, error) = await _servicio.ActualizarAsync(codigo, dto);
        if (error is not null) return BadRequest(new { error });
        if (cliente is null) return NotFound();
        return cliente;
    }
}