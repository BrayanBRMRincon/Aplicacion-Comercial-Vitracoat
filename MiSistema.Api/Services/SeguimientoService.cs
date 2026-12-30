using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public class SeguimientoService
{
    private readonly ComercialContext _db;

    public SeguimientoService(ComercialContext db) => _db = db;

    public async Task<int?> AsesorDeUsuarioAsync(int? usuario, CancellationToken ct)
    {
        if (usuario is null) return null;
        var r = await _db.Database
            .SqlQuery<int?>($"select asesor as \"Value\" from tblusuario where codigo = {usuario}")
            .ToListAsync(ct);
        return r.FirstOrDefault();
    }

    // null = el cliente no existe; false = no es de su asesor; true = puede ver y registrar
    private async Task<bool?> AccesoAsync(int cliente, bool veTodo, int? usuario, CancellationToken ct)
    {
        var id = cliente;
        var asesores = await _db.Database
            .SqlQuery<int?>($"select asesor as \"Value\" from tblcliente where codigo = {id}")
            .ToListAsync(ct);
        if (asesores.Count == 0) return null;
        if (veTodo) return true;

        var propio = await AsesorDeUsuarioAsync(usuario, ct);
        return propio is not null && propio == asesores[0];
    }

    public async Task<List<CategoriaSeguimientoDto>> CategoriasAsync(CancellationToken ct) =>
        await _db.Database.SqlQueryRaw<CategoriaSeguimientoDto>(
            "select codigo as \"Codigo\", nombre as \"Nombre\" from tblcategoriaseguimiento where activo order by nombre")
            .ToListAsync(ct);

    // Devuelve (lista, null) o (null, error)
    public async Task<(List<SeguimientoClienteDto>? Lista, string? Error, int Estado)> ListarAsync(
        int cliente, bool veTodo, int? usuario, CancellationToken ct)
    {
        var acceso = await AccesoAsync(cliente, veTodo, usuario, ct);
        if (acceso is null) return (null, "No se encontró el cliente.", 404);
        if (acceso == false) return (null, "Este cliente no es de su asesor.", 403);

        var id = cliente;
        var lista = await _db.Database.SqlQuery<SeguimientoClienteDto>($@"
            select s.codigo as ""Codigo"", s.cliente as ""Cliente"", s.fecha::timestamp as ""Fecha"",
                   s.categoria as ""Categoria"", c.nombre as ""CategoriaNombre"", s.comentarios as ""Comentarios"",
                   s.usuarionombre as ""UsuarioNombre"", s.creado as ""Creado""
            from tblseguimientocliente s
            left join tblcategoriaseguimiento c on c.codigo = s.categoria
            where s.cliente = {id}
            order by s.fecha desc, s.codigo desc").ToListAsync(ct);
        return (lista, null, 200);
    }

    public async Task<(int? Codigo, string? Error, int Estado)> CrearAsync(
        int cliente, SeguimientoCrearDto dto, bool veTodo, int? usuario, string usuarioNombre, CancellationToken ct)
    {
        var acceso = await AccesoAsync(cliente, veTodo, usuario, ct);
        if (acceso is null) return (null, "No se encontró el cliente.", 404);
        if (acceso == false) return (null, "Este cliente no es de su asesor.", 403);

        var comentarios = (dto.Comentarios ?? "").Trim();
        if (comentarios.Length == 0) return (null, "Escriba el comentario del seguimiento.", 400);
        if (comentarios.Length > 250) return (null, "El comentario supera 250 caracteres.", 400);
        if (dto.Fecha.Date > DateTime.Today.AddDays(1)) return (null, "La fecha del seguimiento no puede ser futura.", 400);
        if (dto.Fecha.Date < DateTime.Today.AddYears(-2)) return (null, "La fecha del seguimiento es demasiado antigua.", 400);

        int? categoria = dto.Categoria is > 0 ? dto.Categoria : null;
        if (categoria is int cat)
        {
            var existe = await _db.Database
                .SqlQuery<int>($"select count(*)::int as \"Value\" from tblcategoriaseguimiento where codigo = {cat} and activo")
                .ToListAsync(ct);
            if (existe.FirstOrDefault() == 0) return (null, "La categoría no es válida.", 400);
        }

        var fecha = DateOnly.FromDateTime(dto.Fecha);
        var id = cliente;
        var nuevo = await _db.Database.SqlQuery<int>($@"
            insert into tblseguimientocliente (cliente, fecha, categoria, comentarios, usuario, usuarionombre)
            values ({id}, {fecha}, {categoria}, {comentarios}, {usuario}, {usuarioNombre})
            returning codigo as ""Value""").ToListAsync(ct);

        return (nuevo.First(), null, 200);
    }
}
