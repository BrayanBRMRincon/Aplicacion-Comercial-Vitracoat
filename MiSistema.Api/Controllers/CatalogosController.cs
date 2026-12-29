using Microsoft.AspNetCore.Mvc;
using MiSistema.Api.Services;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogosController : ControllerBase
{
    private readonly ICatalogoService _servicio;
    public CatalogosController(ICatalogoService servicio) => _servicio = servicio;

    // Lista los catálogos disponibles
    [HttpGet]
    public ActionResult<List<string>> Get() => _servicio.Nombres();

    [HttpGet("{nombre}")]
    public async Task<ActionResult<List<CatalogoDto>>> GetPorNombre(string nombre)
    {
        var lista = await _servicio.ListarAsync(nombre);
        if (lista is null) return NotFound(new { error = "Ese catálogo no existe." });
        return lista;
    }
}
