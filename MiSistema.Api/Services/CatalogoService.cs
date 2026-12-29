using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public interface ICatalogoService
{
    List<string> Nombres();
    Task<List<CatalogoDto>?> ListarAsync(string nombre);
}

public class CatalogoService : ICatalogoService
{
    private readonly Dictionary<string, Func<IQueryable<CatalogoDto>>> _fuentes;

    public CatalogoService(ComercialContext db)
    {
        _fuentes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["acabados"] = () => db.Tblacabados.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["angulos"] = () => db.Tblangulos.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["brillos"] = () => db.Tblbrillos.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["durezas"] = () => db.Tbldurezas.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["espesores"] = () => db.Tblespesors.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["estadosdesarrollo"] = () => db.Tblestadodesarrollos.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["estadosmuestra"] = () => db.Tblestadomuestras.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["flexibilidades"] = () => db.Tblflexibilidads.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["impactosindirectos"] = () => db.Tblimpactoindirectos.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["metodosaplicacion"] = () => db.Tblmetodoaplicacions.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["modosrecuperacion"] = () => db.Tblmodorecuperacions.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["motivospqrs"] = () => db.Tblmotivppqrs.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["pretratamientos"] = () => db.Tblpretratamientos.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["resistenciassalinas"] = () => db.Tblresistenciasalinas.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["resistenciasuv"] = () => db.Tblresistenciauvs.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["sistemas"] = () => db.Tblsistemas.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["sustratos"] = () => db.Tblsustratos.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["tiposdesarrollo"] = () => db.Tbltipodesarrollos.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["tiposluz"] = () => db.Tbltipoluzs.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
            ["tiposmuestra"] = () => db.Tbltipomuestras.Select(x => new CatalogoDto { Codigo = x.Codigo, Nombre = x.Nombre }),
        };
    }

    public List<string> Nombres() => _fuentes.Keys.Order().ToList();

    // null = ese catálogo no existe
    public async Task<List<CatalogoDto>?> ListarAsync(string nombre)
    {
        if (!_fuentes.TryGetValue(nombre, out var fuente)) return null;
        return await fuente().OrderBy(x => x.Codigo).ToListAsync();
    }
}