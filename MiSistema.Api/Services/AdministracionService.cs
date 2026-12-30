using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Shared.Dtos;

namespace MiSistema.Api.Services;

public class FilaAdminUsuario
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public bool Activo { get; set; }
    public int? Asesor { get; set; }
    public string? AsesorNombre { get; set; }
    public DateTime? Creado { get; set; }
}

public class FilaUsuarioRol
{
    public int Usuario { get; set; }
    public int Rol { get; set; }
    public string RolNombre { get; set; } = "";
}

public class FilaRolSimple
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public bool Activo { get; set; }
}

// Administración de usuarios (con varios roles), roles (con su matriz de permisos) y asesores.
// Los métodos devuelven (datos, error, estadoHttp). Si "error" no es null, la operación no se hizo.
public class AdministracionService
{
    public const int MinClave = 8;

    private const string PermisoAdminUsuarios = "admin.usuarios";
    private const string PermisoAdminAsesores = "admin.asesores";
    private const string PermisoAdminRoles = "admin.roles";
    private static readonly string[] PermisosAdmin = [PermisoAdminUsuarios, PermisoAdminAsesores, PermisoAdminRoles];

    private readonly ComercialContext _db;
    private readonly IPasswordHasher<Tblusuario> _hasher;

    public AdministracionService(ComercialContext db, IPasswordHasher<Tblusuario> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    private static (T? Datos, string? Error, int Estado) Falla<T>(string error, int estado = 400) => (default, error, estado);

    private static bool EsAdministrador(string nombre) =>
        nombre.Trim().Equals("administrador", StringComparison.OrdinalIgnoreCase);

    private static bool CorreoValido(string correo) =>
        correo.Contains('@') && MailAddress.TryCreate(correo, out _);

    // =====================================================================
    // Opciones (para los selectores de las pantallas)
    // =====================================================================
    public async Task<AdminOpcionesDto> OpcionesAsync(CancellationToken ct)
    {
        var roles = await _db.Database.SqlQueryRaw<AdminItemDto>(
            "select codigo as \"Codigo\", nombre as \"Texto\" from tblrol where activo order by codigo").ToListAsync(ct);
        var asesores = await _db.Database.SqlQueryRaw<AdminItemDto>(
            "select codigo as \"Codigo\", trim(coalesce(nombres, '') || ' ' || coalesce(apellidos, '')) as \"Texto\" " +
            "from tblasesor order by 2").ToListAsync(ct);
        return new AdminOpcionesDto { Roles = roles, Asesores = asesores };
    }

    // =====================================================================
    // Usuarios
    // =====================================================================
    public async Task<List<AdminUsuarioDto>> UsuariosAsync(CancellationToken ct)
    {
        var filas = await _db.Database.SqlQueryRaw<FilaAdminUsuario>(
            "select u.codigo as \"Codigo\", u.nombre as \"Nombre\", u.correo as \"Correo\", u.activo as \"Activo\", " +
            "u.asesor as \"Asesor\", " +
            "nullif(trim(coalesce(a.nombres, '') || ' ' || coalesce(a.apellidos, '')), '') as \"AsesorNombre\", " +
            "u.creado as \"Creado\" " +
            "from tblusuario u left join tblasesor a on a.codigo = u.asesor " +
            "order by u.nombre").ToListAsync(ct);

        var roles = await _db.Database.SqlQueryRaw<FilaUsuarioRol>(
            "select ur.usuario as \"Usuario\", ur.rol as \"Rol\", r.nombre as \"RolNombre\" " +
            "from tblusuariorol ur join tblrol r on r.codigo = ur.rol order by r.codigo").ToListAsync(ct);

        return filas.Select(f =>
        {
            var suyos = roles.Where(r => r.Usuario == f.Codigo).ToList();
            return new AdminUsuarioDto
            {
                Codigo = f.Codigo,
                Nombre = f.Nombre,
                Correo = f.Correo,
                Activo = f.Activo,
                Asesor = f.Asesor,
                AsesorNombre = f.AsesorNombre,
                Creado = f.Creado,
                Roles = suyos.Select(r => r.Rol).ToList(),
                RolesTexto = string.Join(", ", suyos.Select(r => r.RolNombre))
            };
        }).ToList();
    }

    // Revisa los datos del usuario. Devuelve el mensaje de error o null si todo está bien.
    private async Task<string?> ValidarUsuarioAsync(int codigo, AdminUsuarioGuardarDto d, CancellationToken ct)
    {
        d.Nombre = (d.Nombre ?? "").Trim();
        d.Correo = (d.Correo ?? "").Trim();
        d.Roles = (d.Roles ?? new()).Distinct().ToList();

        if (d.Nombre.Length == 0) return "El nombre es obligatorio.";
        if (d.Nombre.Length > 100) return "El nombre no puede tener más de 100 caracteres.";
        if (d.Correo.Length == 0 || !CorreoValido(d.Correo)) return "Escriba un correo válido.";
        if (d.Correo.Length > 100) return "El correo no puede tener más de 100 caracteres.";

        var repetido = await _db.Database.SqlQuery<int>(
            $"select count(*)::int as \"Value\" from tblusuario where lower(correo) = lower({d.Correo}) and codigo <> {codigo}")
            .ToListAsync(ct);
        if (repetido.FirstOrDefault() > 0) return "Ya existe un usuario con ese correo.";

        if (d.Roles.Count == 0) return "Seleccione al menos un rol.";

        var roles = await _db.Database.SqlQueryRaw<FilaRolSimple>(
            "select codigo as \"Codigo\", nombre as \"Nombre\", activo as \"Activo\" from tblrol").ToListAsync(ct);
        var elegidos = roles.Where(r => d.Roles.Contains(r.Codigo)).ToList();
        if (elegidos.Count != d.Roles.Count) return "Alguno de los roles seleccionados no existe.";

        if (d.Asesor is > 0)
        {
            var existe = await _db.Database.SqlQuery<int>(
                $"select count(*)::int as \"Value\" from tblasesor where codigo = {d.Asesor}").ToListAsync(ct);
            if (existe.FirstOrDefault() == 0) return "El asesor seleccionado no existe.";
        }
        else
        {
            d.Asesor = null;
        }

        // Quien vende necesita un asesor: de él salen sus clientes, pedidos, muestras y desarrollos
        if (elegidos.Any(r => r.Nombre.Trim().Equals("asesor", StringComparison.OrdinalIgnoreCase)) && d.Asesor is null)
            return "Con el rol Asesor debe vincular un asesor.";

        return null;
    }

    // Cuántos usuarios activos conservan el permiso de administrar usuarios (a través de un rol activo)
    private async Task<int> ContarAdministradoresAsync(CancellationToken ct)
    {
        var r = await _db.Database.SqlQueryRaw<int>(
            "select count(distinct ur.usuario)::int as \"Value\" " +
            "from tblusuariorol ur " +
            "join tblusuario u on u.codigo = ur.usuario and u.activo " +
            "join tblrol r on r.codigo = ur.rol and r.activo " +
            "join tblrolpermiso rp on rp.rol = ur.rol and rp.permiso = 'admin.usuarios'").ToListAsync(ct);
        return r.FirstOrDefault();
    }

    private async Task GuardarRolesUsuarioAsync(int usuario, List<int> roles, CancellationToken ct)
    {
        await _db.Database.ExecuteSqlAsync($"delete from tblusuariorol where usuario = {usuario}", ct);
        foreach (var rol in roles)
            await _db.Database.ExecuteSqlAsync($"insert into tblusuariorol (usuario, rol) values ({usuario}, {rol})", ct);
    }

    public async Task<(AdminOkDto? Datos, string? Error, int Estado)> CrearUsuarioAsync(AdminUsuarioGuardarDto d, CancellationToken ct)
    {
        var error = await ValidarUsuarioAsync(0, d, ct);
        if (error is not null) return Falla<AdminOkDto>(error);

        var clave = d.Clave ?? "";
        if (clave.Length < MinClave) return Falla<AdminOkDto>($"La contraseña debe tener al menos {MinClave} caracteres.");

        var hash = _hasher.HashPassword(new Tblusuario(), clave);
        var principal = d.Roles.Min();
        int? asesor = d.Asesor;

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        await _db.Database.ExecuteSqlAsync($@"
            insert into tblusuario (nombre, correo, clavehash, activo, asesor, rol)
            values ({d.Nombre}, {d.Correo}, {hash}, {d.Activo}, cast({asesor} as integer), {principal})", ct);

        var ids = await _db.Database.SqlQuery<int>(
            $"select codigo as \"Value\" from tblusuario where lower(correo) = lower({d.Correo})").ToListAsync(ct);
        var id = ids.First();

        await GuardarRolesUsuarioAsync(id, d.Roles, ct);

        if (await ContarAdministradoresAsync(ct) < 1)
        {
            await tx.RollbackAsync(ct);
            return Falla<AdminOkDto>("Debe quedar al menos un usuario administrador activo.");
        }

        await tx.CommitAsync(ct);
        return (new AdminOkDto { Codigo = id, Mensaje = "Usuario creado." }, null, 200);
    }

    public async Task<(AdminOkDto? Datos, string? Error, int Estado)> EditarUsuarioAsync(
        int codigo, AdminUsuarioGuardarDto d, int? usuarioActual, CancellationToken ct)
    {
        var actual = await _db.Database.SqlQuery<int>(
            $"select rol as \"Value\" from tblusuario where codigo = {codigo}").ToListAsync(ct);
        if (actual.Count == 0) return Falla<AdminOkDto>("El usuario no existe.", 404);

        var error = await ValidarUsuarioAsync(codigo, d, ct);
        if (error is not null) return Falla<AdminOkDto>(error);

        if (usuarioActual == codigo && !d.Activo)
            return Falla<AdminOkDto>("No puede desactivar su propio usuario.");

        // Conserva su rol principal si sigue seleccionado (las pantallas antiguas lo usan); si no, el de menor código
        var principal = d.Roles.Contains(actual[0]) ? actual[0] : d.Roles.Min();
        int? asesor = d.Asesor;

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        await _db.Database.ExecuteSqlAsync($@"
            update tblusuario
               set nombre = {d.Nombre}, correo = {d.Correo}, activo = {d.Activo},
                   asesor = cast({asesor} as integer), rol = {principal}
             where codigo = {codigo}", ct);
        await GuardarRolesUsuarioAsync(codigo, d.Roles, ct);

        if (await ContarAdministradoresAsync(ct) < 1)
        {
            await tx.RollbackAsync(ct);
            return Falla<AdminOkDto>("Debe quedar al menos un usuario administrador activo.");
        }

        await tx.CommitAsync(ct);
        return (new AdminOkDto { Codigo = codigo, Mensaje = "Usuario actualizado." }, null, 200);
    }

    public async Task<(AdminOkDto? Datos, string? Error, int Estado)> ReiniciarClaveAsync(
        int codigo, AdminClaveDto d, CancellationToken ct)
    {
        var clave = d.Clave ?? "";
        if (clave.Length < MinClave) return Falla<AdminOkDto>($"La contraseña debe tener al menos {MinClave} caracteres.");

        var existe = await _db.Database.SqlQuery<int>(
            $"select count(*)::int as \"Value\" from tblusuario where codigo = {codigo}").ToListAsync(ct);
        if (existe.FirstOrDefault() == 0) return Falla<AdminOkDto>("El usuario no existe.", 404);

        var hash = _hasher.HashPassword(new Tblusuario(), clave);
        await _db.Database.ExecuteSqlAsync($"update tblusuario set clavehash = {hash} where codigo = {codigo}", ct);
        return (new AdminOkDto { Codigo = codigo, Mensaje = "Contraseña restablecida." }, null, 200);
    }

    // =====================================================================
    // Roles y permisos
    // =====================================================================
    public async Task<List<AdminRolDto>> RolesAsync(CancellationToken ct) =>
        await _db.Database.SqlQueryRaw<AdminRolDto>(
            "select r.codigo as \"Codigo\", r.nombre as \"Nombre\", r.descripcion as \"Descripcion\", " +
            "r.activo as \"Activo\", r.sistema as \"Sistema\", " +
            "(select count(*) from tblrolpermiso rp where rp.rol = r.codigo)::int as \"Permisos\", " +
            "(select count(*) from tblusuariorol ur where ur.rol = r.codigo)::int as \"Usuarios\" " +
            "from tblrol r order by r.codigo").ToListAsync(ct);

    public async Task<List<AdminPermisoDto>> PermisosAsync(CancellationToken ct) =>
        await _db.Database.SqlQueryRaw<AdminPermisoDto>(
            "select clave as \"Clave\", modulo as \"Modulo\", descripcion as \"Descripcion\" " +
            "from tblpermiso order by orden, clave").ToListAsync(ct);

    public async Task<(AdminRolDetalleDto? Datos, string? Error, int Estado)> RolAsync(int codigo, CancellationToken ct)
    {
        var roles = await _db.Database.SqlQuery<AdminRolDto>($@"
            select r.codigo as ""Codigo"", r.nombre as ""Nombre"", r.descripcion as ""Descripcion"",
                   r.activo as ""Activo"", r.sistema as ""Sistema"", 0 as ""Permisos"", 0 as ""Usuarios""
            from tblrol r where r.codigo = {codigo}").ToListAsync(ct);
        var rol = roles.FirstOrDefault();
        if (rol is null) return Falla<AdminRolDetalleDto>("El rol no existe.", 404);

        var permisos = await _db.Database.SqlQuery<string>(
            $"select permiso as \"Value\" from tblrolpermiso where rol = {codigo} order by 1").ToListAsync(ct);

        return (new AdminRolDetalleDto
        {
            Codigo = rol.Codigo,
            Nombre = rol.Nombre,
            Descripcion = rol.Descripcion,
            Activo = rol.Activo,
            Sistema = rol.Sistema,
            Permisos = permisos
        }, null, 200);
    }

    // Revisa los datos del rol. Devuelve el mensaje de error o null si todo está bien.
    private async Task<string?> ValidarRolAsync(int codigo, AdminRolGuardarDto d, CancellationToken ct)
    {
        d.Nombre = (d.Nombre ?? "").Trim();
        d.Descripcion = string.IsNullOrWhiteSpace(d.Descripcion) ? null : d.Descripcion.Trim();
        d.Permisos = (d.Permisos ?? new()).Distinct().ToList();

        if (d.Nombre.Length == 0) return "El nombre del rol es obligatorio.";
        if (d.Nombre.Length > 30) return "El nombre del rol no puede tener más de 30 caracteres.";
        if (d.Descripcion is { Length: > 150 }) return "La descripción no puede tener más de 150 caracteres.";

        var repetido = await _db.Database.SqlQuery<int>(
            $"select count(*)::int as \"Value\" from tblrol where lower(nombre) = lower({d.Nombre}) and codigo <> {codigo}")
            .ToListAsync(ct);
        if (repetido.FirstOrDefault() > 0) return "Ya existe un rol con ese nombre.";

        var catalogo = await _db.Database.SqlQueryRaw<string>("select clave as \"Value\" from tblpermiso").ToListAsync(ct);
        if (d.Permisos.Any(p => !catalogo.Contains(p))) return "Alguno de los permisos seleccionados no existe.";

        return null;
    }

    private async Task GuardarPermisosRolAsync(int rol, List<string> permisos, CancellationToken ct)
    {
        await _db.Database.ExecuteSqlAsync($"delete from tblrolpermiso where rol = {rol}", ct);
        foreach (var p in permisos)
            await _db.Database.ExecuteSqlAsync($"insert into tblrolpermiso (rol, permiso) values ({rol}, {p})", ct);
    }

    public async Task<(AdminOkDto? Datos, string? Error, int Estado)> CrearRolAsync(AdminRolGuardarDto d, CancellationToken ct)
    {
        var error = await ValidarRolAsync(0, d, ct);
        if (error is not null) return Falla<AdminOkDto>(error);

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        // tblrol.codigo no es automático: se toma el siguiente número
        var sig = await _db.Database.SqlQueryRaw<int>(
            "select (coalesce(max(codigo), 0) + 1)::int as \"Value\" from tblrol").ToListAsync(ct);
        var codigo = sig.First();

        await _db.Database.ExecuteSqlAsync($@"
            insert into tblrol (codigo, nombre, descripcion, activo, sistema)
            values ({codigo}, {d.Nombre}, {d.Descripcion}, {d.Activo}, false)", ct);
        await GuardarPermisosRolAsync(codigo, d.Permisos, ct);

        await tx.CommitAsync(ct);
        return (new AdminOkDto { Codigo = codigo, Mensaje = "Rol creado." }, null, 200);
    }

    public async Task<(AdminOkDto? Datos, string? Error, int Estado)> EditarRolAsync(
        int codigo, AdminRolGuardarDto d, CancellationToken ct)
    {
        var actuales = await _db.Database.SqlQueryRaw<FilaRolSimple>(
            "select codigo as \"Codigo\", nombre as \"Nombre\", activo as \"Activo\" from tblrol").ToListAsync(ct);
        var rol = actuales.FirstOrDefault(r => r.Codigo == codigo);
        if (rol is null) return Falla<AdminOkDto>("El rol no existe.", 404);

        var sistema = await _db.Database.SqlQuery<bool>(
            $"select sistema as \"Value\" from tblrol where codigo = {codigo}").ToListAsync(ct);

        var error = await ValidarRolAsync(codigo, d, ct);
        if (error is not null) return Falla<AdminOkDto>(error);

        // Los roles base conservan su nombre (el sistema los identifica por él)
        if (sistema.FirstOrDefault() && !d.Nombre.Equals(rol.Nombre, StringComparison.OrdinalIgnoreCase))
            return Falla<AdminOkDto>("El nombre de un rol base no se puede cambiar.");

        // El Administrador nunca pierde la administración ni se desactiva
        if (EsAdministrador(rol.Nombre))
        {
            d.Activo = true;
            foreach (var p in PermisosAdmin)
                if (!d.Permisos.Contains(p)) d.Permisos.Add(p);
        }

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        await _db.Database.ExecuteSqlAsync($@"
            update tblrol set nombre = {d.Nombre}, descripcion = {d.Descripcion}, activo = {d.Activo}
            where codigo = {codigo}", ct);
        await GuardarPermisosRolAsync(codigo, d.Permisos, ct);

        if (await ContarAdministradoresAsync(ct) < 1)
        {
            await tx.RollbackAsync(ct);
            return Falla<AdminOkDto>("Con ese cambio no quedaría ningún usuario administrador activo.");
        }

        await tx.CommitAsync(ct);
        return (new AdminOkDto { Codigo = codigo, Mensaje = "Rol actualizado." }, null, 200);
    }

    public async Task<(AdminOkDto? Datos, string? Error, int Estado)> EliminarRolAsync(int codigo, CancellationToken ct)
    {
        var filas = await _db.Database.SqlQuery<bool>(
            $"select sistema as \"Value\" from tblrol where codigo = {codigo}").ToListAsync(ct);
        if (filas.Count == 0) return Falla<AdminOkDto>("El rol no existe.", 404);
        if (filas[0]) return Falla<AdminOkDto>("Los roles base no se pueden eliminar.");

        var usos = await _db.Database.SqlQuery<int>($@"
            select ((select count(*) from tblusuariorol where rol = {codigo}) +
                    (select count(*) from tblusuario where rol = {codigo}))::int as ""Value""").ToListAsync(ct);
        if (usos.FirstOrDefault() > 0)
            return Falla<AdminOkDto>("El rol está asignado a usuarios. Quíteselo primero o desactívelo.");

        await _db.Database.ExecuteSqlAsync($"delete from tblrol where codigo = {codigo}", ct);
        return (new AdminOkDto { Codigo = codigo, Mensaje = "Rol eliminado." }, null, 200);
    }

    // =====================================================================
    // Asesores
    // =====================================================================
    public async Task<List<AdminAsesorDto>> AsesoresAsync(CancellationToken ct) =>
        await _db.Database.SqlQueryRaw<AdminAsesorDto>(
            "select a.codigo as \"Codigo\", coalesce(a.nombres, '') as \"Nombres\", coalesce(a.apellidos, '') as \"Apellidos\", " +
            "a.correo as \"Correo\", a.celular as \"Celular\", " +
            "(select count(*) from tblusuario u where u.asesor = a.codigo)::int as \"Usuarios\", " +
            "(select count(*) from tblcliente c where c.asesor = a.codigo)::int as \"Clientes\" " +
            "from tblasesor a order by a.nombres, a.apellidos").ToListAsync(ct);

    private async Task<string?> ValidarAsesorAsync(int codigo, AdminAsesorGuardarDto d, CancellationToken ct)
    {
        d.Nombres = (d.Nombres ?? "").Trim();
        d.Apellidos = (d.Apellidos ?? "").Trim();
        d.Correo = (d.Correo ?? "").Trim();
        d.Celular = (d.Celular ?? "").Trim();

        if (d.Nombres.Length == 0) return "Los nombres son obligatorios.";
        if (d.Apellidos.Length == 0) return "Los apellidos son obligatorios.";
        if (d.Nombres.Length > 70 || d.Apellidos.Length > 70) return "Nombres y apellidos admiten hasta 70 caracteres.";
        if (d.Correo.Length > 0 && (!CorreoValido(d.Correo) || d.Correo.Length > 100)) return "Escriba un correo válido.";
        if (d.Celular.Length > 0 && (d.Celular.Length > 10 || !d.Celular.All(char.IsDigit)))
            return "El celular debe tener solo números (máximo 10).";

        var repetido = await _db.Database.SqlQuery<int>($@"
            select count(*)::int as ""Value"" from tblasesor
            where lower(trim(coalesce(nombres, ''))) = lower({d.Nombres})
              and lower(trim(coalesce(apellidos, ''))) = lower({d.Apellidos})
              and codigo <> {codigo}").ToListAsync(ct);
        if (repetido.FirstOrDefault() > 0) return "Ya existe un asesor con ese nombre.";

        return null;
    }

    public async Task<(AdminOkDto? Datos, string? Error, int Estado)> CrearAsesorAsync(AdminAsesorGuardarDto d, CancellationToken ct)
    {
        var error = await ValidarAsesorAsync(0, d, ct);
        if (error is not null) return Falla<AdminOkDto>(error);

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        // tblasesor.codigo no es automático: se toma el siguiente número
        var sig = await _db.Database.SqlQueryRaw<int>(
            "select (coalesce(max(codigo), 0) + 1)::int as \"Value\" from tblasesor").ToListAsync(ct);
        var codigo = sig.First();

        await _db.Database.ExecuteSqlAsync($@"
            insert into tblasesor (codigo, nombres, apellidos, correo, celular)
            values ({codigo}, {d.Nombres}, {d.Apellidos}, {d.Correo}, {d.Celular})", ct);

        await tx.CommitAsync(ct);
        return (new AdminOkDto { Codigo = codigo, Mensaje = "Asesor registrado." }, null, 200);
    }

    public async Task<(AdminOkDto? Datos, string? Error, int Estado)> EditarAsesorAsync(
        int codigo, AdminAsesorGuardarDto d, CancellationToken ct)
    {
        var existe = await _db.Database.SqlQuery<int>(
            $"select count(*)::int as \"Value\" from tblasesor where codigo = {codigo}").ToListAsync(ct);
        if (existe.FirstOrDefault() == 0) return Falla<AdminOkDto>("El asesor no existe.", 404);

        var error = await ValidarAsesorAsync(codigo, d, ct);
        if (error is not null) return Falla<AdminOkDto>(error);

        await _db.Database.ExecuteSqlAsync($@"
            update tblasesor set nombres = {d.Nombres}, apellidos = {d.Apellidos}, correo = {d.Correo}, celular = {d.Celular}
            where codigo = {codigo}", ct);
        return (new AdminOkDto { Codigo = codigo, Mensaje = "Asesor actualizado." }, null, 200);
    }
}
