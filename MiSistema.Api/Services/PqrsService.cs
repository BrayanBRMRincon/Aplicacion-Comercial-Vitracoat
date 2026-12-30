using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public class FilaClientePqrs
{
    public string Nombre { get; set; } = "";
    public string? Nit { get; set; }
    public string? Ciudad { get; set; }
}

public class FilaAdjuntoPqrs
{
    public string? Archivo { get; set; }
    public string? Nombre { get; set; }
}

public class PqrsService
{
    public const int MaxBytes = 10 * 1024 * 1024; // 10 MB por adjunto

    private const string Consulta =
        "select t.codigo as \"Codigo\", t.fecha::timestamp as \"Fecha\", t.asesor as \"Asesor\", " +
        "trim(coalesce(a.nombres, '') || ' ' || coalesce(a.apellidos, '')) as \"AsesorNombre\", " +
        "t.cliente as \"Cliente\", t.clientenombre as \"ClienteNombre\", t.nit as \"Nit\", " +
        "t.ciudad as \"Ciudad\", t.ciudadnombre as \"CiudadNombre\", t.contacto as \"Contacto\", " +
        "t.cargo as \"Cargo\", t.telefono as \"Telefono\", t.motivo as \"Motivo\", m.nombre as \"MotivoNombre\", " +
        "m.pidedatoscalidad as \"PideDatosCalidad\", t.tiposolicitud as \"TipoSolicitud\", ts.nombre as \"TipoNombre\", " +
        "t.descripcion as \"Descripcion\", (t.archivo is not null) as \"TieneAdjunto\", t.archivonombre as \"AdjuntoNombre\", " +
        "t.estado as \"Estado\", t.referencia as \"Referencia\", t.codigoproducto as \"CodigoProducto\", " +
        "t.lote as \"Lote\", t.cantidad as \"Cantidad\", t.respuesta as \"Respuesta\", t.respondio as \"Respondio\", " +
        "t.comentariosgerencia as \"ComentariosGerencia\", " +
        "t.cerrado as \"Cerrado\", t.usuarionombre as \"UsuarioNombre\", t.creado as \"Creado\", " +
        "false as \"PuedeResponder\" " +
        "from tblpqrs t " +
        "join tblmotivopqrs m on m.codigo = t.motivo " +
        "join tbltiposolicitudpqrs ts on ts.codigo = t.tiposolicitud " +
        "left join tblasesor a on a.codigo = t.asesor";

    private readonly ComercialContext _db;
    private readonly IAlmacenArchivos _almacen;

    public PqrsService(ComercialContext db, IAlmacenArchivos almacen)
    {
        _db = db;
        _almacen = almacen;
    }

    public async Task<int?> AsesorDeUsuarioAsync(int? usuario, CancellationToken ct)
    {
        if (usuario is null) return null;
        var r = await _db.Database
            .SqlQuery<int?>($"select asesor as \"Value\" from tblusuario where codigo = {usuario}")
            .ToListAsync(ct);
        return r.FirstOrDefault();
    }

    // Qué PQRS puede ver quien consulta:
    //  "mias":       las que montó él o las de su asesor
    //  "recibidas":  las de las áreas (motivos) que atiende; Administrador y Gerencia, todas
    //  "cualquiera": detalle, cualquiera de las dos
    private static (string Sql, List<object> Args) Alcance(string vista, bool veTodo, int? usuario, int? asesor, int? codigo = null)
    {
        var condiciones = new List<string>();
        var args = new List<object>();

        string P(object valor)
        {
            args.Add(valor);
            return "{" + (args.Count - 1) + "}";
        }

        if (codigo is int c) condiciones.Add("t.codigo = " + P(c));

        var u = usuario ?? -1;
        var a = asesor ?? -1;

        if (vista == "mias")
        {
            var pu = P(u);
            var pa = P(a);
            condiciones.Add($"(t.usuario = {pu} or t.asesor = {pa})");
        }
        else if (!veTodo)
        {
            var pu = P(u);
            var areas = $"t.motivo in (select motivo from tblmotivopqrsusuario where usuario = {pu})";
            if (vista == "recibidas")
            {
                condiciones.Add(areas);
            }
            else
            {
                var pa = P(a);
                condiciones.Add($"(t.usuario = {pu} or t.asesor = {pa} or {areas})");
            }
        }

        return (condiciones.Count == 0 ? "" : " where " + string.Join(" and ", condiciones), args);
    }

    private async Task MarcarPuedeResponderAsync(List<PqrsDto> filas, bool responderTodas, int? usuario, CancellationToken ct)
    {
        if (filas.Count == 0) return;
        if (responderTodas)
        {
            foreach (var f in filas) f.PuedeResponder = true;
            return;
        }

        var id = usuario ?? -1;
        var motivos = await _db.Database
            .SqlQuery<int>($"select motivo as \"Value\" from tblmotivopqrsusuario where usuario = {id}")
            .ToListAsync(ct);
        foreach (var f in filas) f.PuedeResponder = motivos.Contains(f.Motivo);
    }

    public async Task<PqrsOpcionesDto> OpcionesAsync(CancellationToken ct)
    {
        var motivos = await _db.Database.SqlQueryRaw<MotivoPqrsDto>(
            "select codigo as \"Codigo\", nombre as \"Nombre\", pidedatoscalidad as \"PideDatosCalidad\" " +
            "from tblmotivopqrs where activo order by codigo").ToListAsync(ct);
        var tipos = await _db.Database.SqlQueryRaw<TipoSolicitudPqrsDto>(
            "select codigo as \"Codigo\", nombre as \"Nombre\", descripcion as \"Descripcion\" " +
            "from tbltiposolicitudpqrs where activo order by codigo").ToListAsync(ct);
        return new PqrsOpcionesDto { Motivos = motivos, Tipos = tipos };
    }

    public async Task<List<PqrsDto>> ListarAsync(string vista, bool veTodo, bool responderTodas, int? usuario, int? asesor, CancellationToken ct)
    {
        var (donde, args) = Alcance(vista, veTodo, usuario, asesor);
        var lista = await _db.Database
            .SqlQueryRaw<PqrsDto>(Consulta + donde + " order by t.codigo desc", args.ToArray())
            .ToListAsync(ct);
        await MarcarPuedeResponderAsync(lista, responderTodas, usuario, ct);
        return lista;
    }

    public async Task<PqrsDto?> ObtenerAsync(int codigo, bool veTodo, bool responderTodas, int? usuario, int? asesor, CancellationToken ct)
    {
        var (donde, args) = Alcance("cualquiera", veTodo, usuario, asesor, codigo);
        var lista = await _db.Database
            .SqlQueryRaw<PqrsDto>(Consulta + donde, args.ToArray())
            .ToListAsync(ct);
        await MarcarPuedeResponderAsync(lista, responderTodas, usuario, ct);
        return lista.FirstOrDefault();
    }

    public async Task<(int? Codigo, string? Error)> CrearAsync(
        PqrsCrearDto dto, bool veTodo, int? usuario, string usuarioNombre, CancellationToken ct)
    {
        // Quien tiene un asesor ligado monta PQRS solo a nombre de su asesor;
        // quien ve todas las PQRS (Administrador, Gerencia) puede elegir cualquier asesor
        var asesorId = dto.Asesor;
        if (!veTodo)
        {
            var propio = await AsesorDeUsuarioAsync(usuario, ct);
            if (propio is null) return (null, "Su usuario no tiene un asesor asignado.");
            asesorId = propio.Value;
        }
        if (asesorId <= 0) return (null, "Seleccione el asesor.");
        if (dto.Cliente <= 0) return (null, "Seleccione el cliente.");

        var contacto = (dto.Contacto ?? "").Trim();
        var cargo = (dto.Cargo ?? "").Trim();
        var telefono = (dto.Telefono ?? "").Trim();
        var descripcion = (dto.Descripcion ?? "").Trim();

        if (contacto.Length == 0) return (null, "Escriba la persona de contacto.");
        if (cargo.Length == 0) return (null, "Escriba el cargo.");
        if (telefono.Length == 0) return (null, "Escriba el teléfono o celular.");
        if (descripcion.Length == 0) return (null, "Escriba la descripción de la PQRS.");
        if (contacto.Length > 100 || cargo.Length > 100) return (null, "El contacto o el cargo es demasiado largo.");
        if (telefono.Length > 30) return (null, "El teléfono es demasiado largo.");
        if (descripcion.Length > 2000) return (null, "La descripción supera 2000 caracteres.");

        // El cliente debe existir y ser de ese asesor; sus datos se leen de la base
        var clienteId = dto.Cliente;
        var clientes = await _db.Database.SqlQuery<FilaClientePqrs>($@"
            select nombre as ""Nombre"", nit as ""Nit"", ciudad as ""Ciudad""
            from tblcliente where codigo = {clienteId} and asesor = {asesorId}").ToListAsync(ct);
        var cliente = clientes.FirstOrDefault();
        if (cliente is null) return (null, "El cliente no pertenece al asesor seleccionado.");

        var motivoId = dto.Motivo;
        var motivos = await _db.Database.SqlQuery<bool>($@"
            select pidedatoscalidad as ""Value"" from tblmotivopqrs where codigo = {motivoId} and activo").ToListAsync(ct);
        if (motivos.Count == 0) return (null, "Seleccione el motivo.");
        var pideCalidad = motivos[0];

        var tipoId = dto.TipoSolicitud;
        var tipos = await _db.Database.SqlQuery<int>($@"
            select codigo as ""Value"" from tbltiposolicitudpqrs where codigo = {tipoId} and activo").ToListAsync(ct);
        if (tipos.Count == 0) return (null, "Seleccione el tipo de solicitud.");

        string? referencia = null, codigoProducto = null, lote = null;
        decimal? cantidad = null;
        if (pideCalidad)
        {
            referencia = (dto.Referencia ?? "").Trim();
            codigoProducto = (dto.CodigoProducto ?? "").Trim();
            lote = (dto.Lote ?? "").Trim();
            cantidad = dto.Cantidad;
            if (referencia.Length == 0) return (null, "Escriba la referencia.");
            if (codigoProducto.Length == 0) return (null, "Escriba el código.");
            if (lote.Length == 0) return (null, "Escriba el lote.");
            if (cantidad is null || cantidad <= 0) return (null, "Escriba una cantidad mayor a cero.");
            if (cantidad > 999999999999m) return (null, "La cantidad es demasiado grande.");
            if (referencia.Length > 150 || codigoProducto.Length > 60 || lote.Length > 60)
                return (null, "La referencia, el código o el lote es demasiado largo.");
            cantidad = Math.Round(cantidad.Value, 2);
        }

        var bytes = dto.Adjunto;
        if (bytes is null || bytes.Length == 0) return (null, "Adjunte el PDF de la PQRS.");
        if (bytes.Length > MaxBytes) return (null, "El adjunto supera 10 MB.");
        if (bytes.Length < 5 || bytes[0] != 0x25 || bytes[1] != 0x50 || bytes[2] != 0x44 || bytes[3] != 0x46)
            return (null, "El archivo no es un PDF válido.");

        var nombreArchivo = Path.GetFileName(dto.AdjuntoNombre ?? "pqrs.pdf");
        if (nombreArchivo.Length > 200) nombreArchivo = nombreArchivo[^200..];
        var clave = $"pqrs/{DateTime.UtcNow:yyyy}/{Guid.NewGuid():N}.pdf";

        await _almacen.GuardarAsync(clave, bytes, "application/pdf", ct);

        var ciudadNombre = (dto.CiudadNombre ?? "").Trim();
        if (ciudadNombre.Length > 100) ciudadNombre = ciudadNombre[..100];
        var nombreCliente = cliente.Nombre.Length > 200 ? cliente.Nombre[..200] : cliente.Nombre;
        var nit = (cliente.Nit ?? "").Trim();
        if (nit.Length > 30) nit = nit[..30];
        var ciudad = cliente.Ciudad;
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        var nuevo = await _db.Database.SqlQuery<int>($@"
            insert into tblpqrs
                (fecha, asesor, cliente, clientenombre, nit, ciudad, ciudadnombre, contacto, cargo, telefono,
                 motivo, tiposolicitud, descripcion, archivo, archivonombre, estado,
                 referencia, codigoproducto, lote, cantidad, usuario, usuarionombre)
            values
                ({hoy}, {asesorId}, {clienteId}, {nombreCliente}, {nit}, {ciudad}, {ciudadNombre}, {contacto}, {cargo}, {telefono},
                 {motivoId}, {tipoId}, {descripcion}, {clave}, {nombreArchivo}, 'Abierto',
                 {referencia}, {codigoProducto}, {lote}, {cantidad}, {usuario}, {usuarioNombre})
            returning codigo as ""Value""").ToListAsync(ct);

        return (nuevo.First(), null);
    }

    // El área encargada (o quien puede responder todas) responde y abre o cierra la PQRS. Devuelve el error o null.
    public async Task<string?> ResponderAsync(
        int codigo, PqrsRespuestaDto dto, bool responderTodas, int? usuario, string usuarioNombre, CancellationToken ct)
    {
        var estado = dto.Estado switch
        {
            "Abierto" => "Abierto",
            "Cerrado" => "Cerrado",
            _ => null
        };
        if (estado is null) return "El estado debe ser Abierto o Cerrado.";

        var texto = string.IsNullOrWhiteSpace(dto.Respuesta) ? null : dto.Respuesta.Trim();
        if ((texto?.Length ?? 0) > 2000) return "La respuesta supera 2000 caracteres.";
        if (estado == "Cerrado" && texto is null) return "Escriba la respuesta antes de cerrar la PQRS.";

        var id = codigo;
        var motivos = await _db.Database
            .SqlQuery<int>($"select motivo as \"Value\" from tblpqrs where codigo = {id}")
            .ToListAsync(ct);
        if (motivos.Count == 0) return "No se encontró la PQRS.";

        if (!responderTodas)
        {
            var motivo = motivos[0];
            var u = usuario ?? -1;
            var atiende = await _db.Database.SqlQuery<int>($@"
                select count(*)::int as ""Value"" from tblmotivopqrsusuario
                where usuario = {u} and motivo = {motivo}").ToListAsync(ct);
            if (atiende.FirstOrDefault() == 0) return "No tiene permiso para responder esta PQRS.";
        }

        DateTime? cerrado = estado == "Cerrado" ? DateTime.UtcNow : null;
        await _db.Database.ExecuteSqlAsync($@"
            update tblpqrs set respuesta = {texto}, estado = {estado}, respondio = {usuarioNombre}, cerrado = {cerrado}
            where codigo = {id}", ct);
        return null;
    }

    // Gerencia comenta sin tocar la respuesta ni el estado. Devuelve el error o null.
    public async Task<string?> ComentarGerenciaAsync(int codigo, string? comentario, CancellationToken ct)
    {
        var texto = string.IsNullOrWhiteSpace(comentario) ? null : comentario.Trim();
        if ((texto?.Length ?? 0) > 500) return "El comentario supera 500 caracteres.";

        var id = codigo;
        var existe = await _db.Database
            .SqlQuery<int>($"select count(*)::int as \"Value\" from tblpqrs where codigo = {id}")
            .ToListAsync(ct);
        if (existe.FirstOrDefault() == 0) return "No se encontró la PQRS.";

        await _db.Database.ExecuteSqlAsync($"update tblpqrs set comentariosgerencia = {texto} where codigo = {id}", ct);
        return null;
    }

    public async Task<ArchivoDescargaDto?> ObtenerAdjuntoAsync(
        int codigo, bool veTodo, int? usuario, int? asesor, CancellationToken ct)
    {
        var (donde, args) = Alcance("cualquiera", veTodo, usuario, asesor, codigo);
        var filas = await _db.Database
            .SqlQueryRaw<FilaAdjuntoPqrs>(
                "select t.archivo as \"Archivo\", t.archivonombre as \"Nombre\" from tblpqrs t" + donde,
                args.ToArray())
            .ToListAsync(ct);
        var fila = filas.FirstOrDefault();
        if (fila?.Archivo is null) return null;

        var contenido = await _almacen.LeerAsync(fila.Archivo, ct);
        if (contenido is null) return null;

        return new ArchivoDescargaDto { Nombre = fila.Nombre ?? "pqrs.pdf", Contenido = contenido };
    }
}
