using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _servicio;
    public PedidosController(IPedidoService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<PedidoDto>>> Get(
        [FromQuery] int? asesor, [FromQuery] int? cliente, [FromQuery] int? estado)
        => await _servicio.ListarAsync(asesor, cliente, estado);

    [HttpGet("estados")]
    public async Task<ActionResult<List<EstadoPedidoDto>>> GetEstados()
        => await _servicio.ListarEstadosAsync();

    [HttpGet("{codigo:int}")]
    public async Task<ActionResult<PedidoDto>> GetPorCodigo(int codigo)
    {
        var pedido = await _servicio.ObtenerAsync(codigo);
        if (pedido is null) return NotFound();
        return pedido;
    }

    [HttpPost]
    public async Task<ActionResult<PedidoDto>> Post(PedidoCrearDto dto)
    {
        var (pedido, error) = await _servicio.CrearAsync(dto);
        if (error is not null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetPorCodigo), new { codigo = pedido!.Codigo }, pedido);
    }

    [HttpPut("{codigo:int}")]
    public async Task<ActionResult<PedidoDto>> Put(int codigo, PedidoEditarDto dto)
    {
        var (pedido, error) = await _servicio.ActualizarAsync(codigo, dto);
        if (error is not null) return BadRequest(new { error });
        if (pedido is null) return NotFound();
        return pedido;
    }
}