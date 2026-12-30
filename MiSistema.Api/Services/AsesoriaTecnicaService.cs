using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public class FilaInforme
{
    public string? Archivo { get; set; }
    public string? Nombre { get; set; }
    public int? Usuario { get; set; }
}

public class AsesoriaTecnicaService
{
    public const int MaxBytes = 10 * 1024 * 1024; // 10 MB por informe

    private const string Consulta =
        "select t.codigo as \"Codigo\", t.fecha::timestamp as \"Fecha\", t.asesor as \"Asesor\", " +
        "trim(coalesce(a.nombres, '') || ' ' || coalesce(a.apellidos, '')) as \"AsesorNombre\", " +
        "t.cliente as \"Cliente\", t.clientenombre as \"ClienteNombre\", t.ciudad as \"Ciudad\", " +
        "t.ciudadnombre as \"CiudadNombre\", t.correocliente as \"CorreoCliente\", t.descripcion as \"Descripcion\", " +
        "(t.archivo is not null) as \"TieneInforme\", t.archivonombre as \"InformeNombre\", " +
        "t.comentarios as \"Comentarios\", t.comentariosasesor as \"ComentariosAsesor\", " +
        "t.comentariosgerencia as \"ComentariosGerencia\", t.usuarionombre as \"UsuarioNombre\", t.creado as \"Creado\" " +
        "from tblasesoriatecnica t left join tblasesor a on a.codigo = t.asesor";

    private readonly ComercialContext _db;
    private readonly IAlmacenArchivos _almacen;

    public AsesoriaTecnicaService(ComercialContext db, IAlmacenArchivos almacen)
    {
        _db = db;
        _almacen = almacen;
    }

    // Arma el filtro de visibilidad: quien tiene asesor ve las de sus clientes y quien monta informes ve los que montó (ambas cosas si tiene las dos)
    private static (string Sql, List<object> Args) Filtro(int? asesor, int? usuario, int? codigo = null, int desde = 0)
    {
        var condiciones = new List<string>();
        var args = new List<object>();

        void Agregar(string columna, object valor)
        {
            condiciones.Add($"{columna} = {{{args.Count + desde}}}");
            args.Add(valor);
        }

        if (codigo is int c) Agregar("t.codigo", c);

        if (asesor is int a && usuario is int u)
        {
            // Ve los informes de sus clientes (asesor) o los que montó él mismo (usuario)
            var i = args.Count + desde;
            condiciones.Add($"(t.asesor = {{{i}}} or t.usuario = {{{i + 1}}})");
            args.Add(a);
            args.Add(u);
        }
        else
        {
            if (asesor is int a2) Agregar("t.asesor", a2);
            if (usuario is int u2) Agregar("t.usuario", u2);
        }

        return (condiciones.Count == 0 ? "" : " where " + string.Join(" and ", condiciones), args);
    }

    public async Task<int?> AsesorDeUsuarioAsync(int? usuario, CancellationToken ct)
    {
        if (usuario is null) return null;
        var r = await _db.Database
            .SqlQuery<int?>($"select asesor as \"Value\" from tblusuario where codigo = {usuario}")
            .ToListAsync(ct);
        return r.FirstOrDefault();
    }

    public async Task<List<AsesoriaTecnicaDto>> ListarAsync(int? asesor, int? usuario, CancellationToken ct)
    {
        var (donde, args) = Filtro(asesor, usuario);
        return await _db.Database
            .SqlQueryRaw<AsesoriaTecnicaDto>(Consulta + donde + " order by t.codigo desc", args.ToArray())
            .ToListAsync(ct);
    }

    public async Task<AsesoriaTecnicaDto?> ObtenerAsync(int codigo, int? asesor, int? usuario, CancellationToken ct)
    {
        var (donde, args) = Filtro(asesor, usuario, codigo);
        var lista = await _db.Database
            .SqlQueryRaw<AsesoriaTecnicaDto>(Consulta + donde, args.ToArray())
            .ToListAsync(ct);
        return lista.FirstOrDefault();
    }

    // campo: "asesor" o "gerencia". Devuelve null si todo salió bien, o el mensaje de error
    public async Task<string?> ComentarAsync(int codigo, string campo, string? texto, int? asesor, CancellationToken ct)
    {
        texto = string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        if ((texto?.Length ?? 0) > 500) return "El comentario supera 500 caracteres.";

        var columna = campo == "asesor" ? "comentariosasesor" : "comentariosgerencia";
        // El parámetro {0} es el comentario; los del filtro empiezan en {1}
        var (donde, args) = Filtro(asesor, null, codigo, desde: 1);
        args.Insert(0, (object?)texto ?? DBNull.Value);

        var filas = await _db.Database.ExecuteSqlRawAsync(
            $"update tblasesoriatecnica t set {columna} = {{0}}{donde}", args.ToArray());
        return filas == 0 ? "No se encontró el informe." : null;
    }

    public async Task<(int? Codigo, string? Error)> CrearAsync(
        AsesoriaTecnicaCrearDto dto, int? usuario, string usuarioNombre, CancellationToken ct)
    {
        if (dto.Asesor <= 0) return (null, "Seleccione el asesor.");
        if (dto.Cliente <= 0 || string.IsNullOrWhiteSpace(dto.ClienteNombre)) return (null, "Seleccione el cliente.");
        if (string.IsNullOrWhiteSpace(dto.Ciudad)) return (null, "El cliente no tiene ciudad.");
        if (dto.Fecha.Date > DateTime.Today.AddDays(1)) return (null, "La fecha de la asesoría no puede ser futura.");

        var correo = (dto.CorreoCliente ?? "").Trim();
        if (correo.Length == 0 || correo.Length > 150 || !correo.Contains('@') || !MailAddress.TryCreate(correo, out _))
            return (null, "El correo del cliente no es válido.");

        if (dto.ClienteNombre.Length > 150) return (null, "El nombre del cliente es demasiado largo.");
        if ((dto.Descripcion?.Length ?? 0) > 250) return (null, "La descripción supera 250 caracteres.");
        if ((dto.Comentarios?.Length ?? 0) > 500) return (null, "Los comentarios superan 500 caracteres.");

        var bytes = dto.Informe;
        if (bytes is null || bytes.Length == 0) return (null, "Adjunte el informe en PDF.");
        if (bytes.Length > MaxBytes) return (null, "El informe supera 10 MB.");
        if (bytes.Length < 5 || bytes[0] != 0x25 || bytes[1] != 0x50 || bytes[2] != 0x44 || bytes[3] != 0x46)
            return (null, "El archivo no es un PDF válido.");

        var existe = await _db.Database
            .SqlQuery<int>($"select count(*)::int as \"Value\" from tblasesor where codigo = {dto.Asesor}")
            .ToListAsync(ct);
        if (existe.FirstOrDefault() == 0) return (null, "El asesor no existe.");

        var nombreArchivo = Path.GetFileName(dto.InformeNombre ?? "informe.pdf");
        if (nombreArchivo.Length > 200) nombreArchivo = nombreArchivo[^200..];
        var clave = $"asesorias-tecnicas/{DateTime.UtcNow:yyyy}/{Guid.NewGuid():N}.pdf";

        await _almacen.GuardarAsync(clave, bytes, "application/pdf", ct);

        var fecha = DateOnly.FromDateTime(dto.Fecha);
        var descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();
        var comentarios = string.IsNullOrWhiteSpace(dto.Comentarios) ? null : dto.Comentarios.Trim();
        var ciudadNombre = dto.CiudadNombre ?? "";
        var clienteNombre = dto.ClienteNombre.Trim();

        var nuevo = await _db.Database.SqlQuery<int>($@"
            insert into tblasesoriatecnica
                (fecha, asesor, cliente, clientenombre, ciudad, ciudadnombre, correocliente,
                 descripcion, archivo, archivonombre, comentarios, usuario, usuarionombre)
            values
                ({fecha}, {dto.Asesor}, {dto.Cliente}, {clienteNombre}, {dto.Ciudad}, {ciudadNombre}, {correo},
                 {descripcion}, {clave}, {nombreArchivo}, {comentarios}, {usuario}, {usuarioNombre})
            returning codigo as ""Value""").ToListAsync(ct);

        return (nuevo.First(), null);
    }

    public async Task<ArchivoDescargaDto?> ObtenerInformeAsync(int codigo, int? asesor, int? usuario, CancellationToken ct)
    {
        var (donde, args) = Filtro(asesor, usuario, codigo);
        var filas = await _db.Database
            .SqlQueryRaw<FilaInforme>(
                "select t.archivo as \"Archivo\", t.archivonombre as \"Nombre\", t.usuario as \"Usuario\" from tblasesoriatecnica t" + donde,
                args.ToArray())
            .ToListAsync(ct);
        var fila = filas.FirstOrDefault();
        if (fila?.Archivo is null) return null;

        var contenido = await _almacen.LeerAsync(fila.Archivo, ct);
        if (contenido is null) return null;

        return new ArchivoDescargaDto { Nombre = fila.Nombre ?? "informe.pdf", Contenido = contenido };
    }
}
