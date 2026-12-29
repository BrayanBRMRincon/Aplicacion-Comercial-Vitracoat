using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface IDesarrolloService
{
    Task<List<DesarrolloDto>> ListarAsync(int? asesor, int? cliente, int? estado);
    Task<DesarrolloDto?> ObtenerAsync(int codigo);
    Task<(DesarrolloDto? Desarrollo, string? Error)> CrearAsync(DesarrolloCrearDto dto);
    Task<(DesarrolloDto? Desarrollo, string? Error)> ActualizarAsync(int codigo, DesarrolloEditarDto dto);
}

public class DesarrolloService : IDesarrolloService
{
    private readonly ComercialContext _db;
    public DesarrolloService(ComercialContext db) => _db = db;

    private static readonly Expression<Func<Tbldesarrollo, DesarrolloDto>> Mapa = d => new DesarrolloDto
    {
        Codigo = d.Codigo,
        Fecha = d.Fecha,
        Cliente = d.Cliente,
        ClienteNombre = d.ClienteNavigation.Nombre,
        Asesor = d.Asesor,
        AsesorNombre = d.AsesorNavigation.Nombres + " " + d.AsesorNavigation.Apellidos,
        Nit = d.Nit,
        Contacto = d.Contacto,
        Celular = d.Celular,
        TipoDesarrollo = d.Tipodesarrollo,
        TipoDesarrolloNombre = d.TipodesarrolloNavigation.Nombre,
        TipoMuestra = d.Tipomuestra,
        TipoMuestraNombre = d.TipomuestraNavigation.Nombre,
        InformacionTransporte = d.Informaciontransporte,
        PrecioObjetivo = d.Precioobjetivo,
        ConsumoEstimado = d.Consumoestimado,
        NombreColor = d.Nombrecolor,
        Sistema = d.Sistema,
        Acabado = d.Acabado,
        Sustrato = d.Sustrato,
        Pretratamiento = d.Pretratamiento,
        MetodoAplicacion = d.Metodoaplicacion,
        ModoRecuperacion = d.Modorecuperacion,
        TipoLuz = d.Tipoluz,
        TiempoCurado = d.Tiempocurado,
        TemperaturaCurado = d.Temperaturacurado,
        Brillo = d.Brillo,
        Angulo = d.Angulo,
        Espesor = d.Espesor,
        Flexibilidad = d.Flexibilidad,
        ResistenciaSalina = d.Resistenciasalina,
        ResistenciaUv = d.Resistenciauv,
        ImpactoIndirecto = d.Impactoindirecto,
        Dureza = d.Dureza,
        Estado = d.Estadodesarrollo,
        EstadoNombre = d.EstadodesarrolloNavigation.Nombre,
        ObservacionesAsesor = d.Observacionesasesor,
        GeneroVenta = d.Generoventa,
        CantidadVendida = d.Cantidadvendida
    };

    public async Task<List<DesarrolloDto>> ListarAsync(int? asesor, int? cliente, int? estado)
    {
        var consulta = _db.Tbldesarrollos.AsNoTracking();
        if (asesor.HasValue) consulta = consulta.Where(d => d.Asesor == asesor);
        if (cliente.HasValue) consulta = consulta.Where(d => d.Cliente == cliente);
        if (estado.HasValue) consulta = consulta.Where(d => d.Estadodesarrollo == estado);

        return await consulta.OrderByDescending(d => d.Fecha).Select(Mapa).ToListAsync();
    }

    public Task<DesarrolloDto?> ObtenerAsync(int codigo) =>
        _db.Tbldesarrollos.AsNoTracking()
            .Where(d => d.Codigo == codigo)
            .Select(Mapa)
            .FirstOrDefaultAsync();

    // Verifica que cada código escogido exista en su tabla
    private async Task<string?> ValidarAsync(DesarrolloCrearDto dto)
    {
        var revisiones = new (string Nombre, Func<Task<bool>> Existe)[]
        {
            ("cliente",              () => _db.Tblclientes.AnyAsync(x => x.Codigo == dto.Cliente)),
            ("asesor",               () => _db.Tblasesors.AnyAsync(x => x.Codigo == dto.Asesor)),
            ("tipo de desarrollo",   () => _db.Tbltipodesarrollos.AnyAsync(x => x.Codigo == dto.TipoDesarrollo)),
            ("tipo de muestra",      () => _db.Tbltipomuestras.AnyAsync(x => x.Codigo == dto.TipoMuestra)),
            ("sistema",              () => _db.Tblsistemas.AnyAsync(x => x.Codigo == dto.Sistema)),
            ("acabado",              () => _db.Tblacabados.AnyAsync(x => x.Codigo == dto.Acabado)),
            ("sustrato",             () => _db.Tblsustratos.AnyAsync(x => x.Codigo == dto.Sustrato)),
            ("pretratamiento",       () => _db.Tblpretratamientos.AnyAsync(x => x.Codigo == dto.Pretratamiento)),
            ("método de aplicación", () => _db.Tblmetodoaplicacions.AnyAsync(x => x.Codigo == dto.MetodoAplicacion)),
            ("modo de recuperación", () => _db.Tblmodorecuperacions.AnyAsync(x => x.Codigo == dto.ModoRecuperacion)),
            ("tipo de luz",          () => _db.Tbltipoluzs.AnyAsync(x => x.Codigo == dto.TipoLuz)),
            ("brillo",               () => _db.Tblbrillos.AnyAsync(x => x.Codigo == dto.Brillo)),
            ("ángulo",               () => _db.Tblangulos.AnyAsync(x => x.Codigo == dto.Angulo)),
            ("espesor",              () => _db.Tblespesors.AnyAsync(x => x.Codigo == dto.Espesor)),
            ("flexibilidad",         () => _db.Tblflexibilidads.AnyAsync(x => x.Codigo == dto.Flexibilidad)),
            ("resistencia salina",   () => _db.Tblresistenciasalinas.AnyAsync(x => x.Codigo == dto.ResistenciaSalina)),
            ("resistencia UV",       () => _db.Tblresistenciauvs.AnyAsync(x => x.Codigo == dto.ResistenciaUv)),
            ("impacto indirecto",    () => _db.Tblimpactoindirectos.AnyAsync(x => x.Codigo == dto.ImpactoIndirecto)),
            ("dureza",               () => _db.Tbldurezas.AnyAsync(x => x.Codigo == dto.Dureza)),
        };

        foreach (var (nombre, existe) in revisiones)
            if (!await existe())
                return $"El valor seleccionado para {nombre} no existe.";

        return null;
    }

    // Copia los campos del DTO a la entidad (sirve para crear y editar)
    private static void Aplicar(Tbldesarrollo e, DesarrolloCrearDto dto)
    {
        e.Cliente = dto.Cliente;
        e.Asesor = dto.Asesor;
        e.Nit = string.IsNullOrWhiteSpace(dto.Nit) ? null : dto.Nit.Trim();
        e.Contacto = dto.Contacto.Trim();
        e.Celular = dto.Celular.Trim();
        e.Tipodesarrollo = dto.TipoDesarrollo;
        e.Tipomuestra = dto.TipoMuestra;
        e.Informaciontransporte = dto.InformacionTransporte.Trim();
        e.Precioobjetivo = dto.PrecioObjetivo;
        e.Consumoestimado = dto.ConsumoEstimado;
        e.Nombrecolor = dto.NombreColor.Trim();
        e.Sistema = dto.Sistema;
        e.Acabado = dto.Acabado;
        e.Sustrato = dto.Sustrato;
        e.Pretratamiento = dto.Pretratamiento;
        e.Metodoaplicacion = dto.MetodoAplicacion;
        e.Modorecuperacion = dto.ModoRecuperacion;
        e.Tipoluz = dto.TipoLuz;
        e.Tiempocurado = dto.TiempoCurado;
        e.Temperaturacurado = dto.TemperaturaCurado;
        e.Brillo = dto.Brillo;
        e.Angulo = dto.Angulo;
        e.Espesor = dto.Espesor;
        e.Flexibilidad = dto.Flexibilidad;
        e.Resistenciasalina = dto.ResistenciaSalina;
        e.Resistenciauv = dto.ResistenciaUv;
        e.Impactoindirecto = dto.ImpactoIndirecto;
        e.Dureza = dto.Dureza;
        e.Observacionesasesor = dto.ObservacionesAsesor?.Trim();
    }

    public async Task<(DesarrolloDto? Desarrollo, string? Error)> CrearAsync(DesarrolloCrearDto dto)
    {
        var error = await ValidarAsync(dto);
        if (error is not null) return (null, error);

        // Fecha y Estado no se asignan: la base usa sus valores por defecto
        var desarrollo = new Tbldesarrollo();
        Aplicar(desarrollo, dto);

        _db.Tbldesarrollos.Add(desarrollo);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(desarrollo.Codigo), null);
    }

    // (null, null) = el desarrollo no existe
    public async Task<(DesarrolloDto? Desarrollo, string? Error)> ActualizarAsync(int codigo, DesarrolloEditarDto dto)
    {
        var desarrollo = await _db.Tbldesarrollos.FindAsync(codigo);
        if (desarrollo is null) return (null, null);

        if (!await _db.Tblestadodesarrollos.AnyAsync(e => e.Codigo == dto.Estado))
            return (null, "El estado no existe.");

        var error = await ValidarAsync(dto);
        if (error is not null) return (null, error);

        Aplicar(desarrollo, dto);
        desarrollo.Estadodesarrollo = dto.Estado;
        desarrollo.Generoventa = dto.GeneroVenta;
        desarrollo.Cantidadvendida = dto.CantidadVendida;

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(codigo), null);
    }
}