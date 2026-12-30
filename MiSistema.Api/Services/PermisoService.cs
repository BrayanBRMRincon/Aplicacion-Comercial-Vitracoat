using Microsoft.EntityFrameworkCore;
using MiSistema.Api.Data;

namespace MiSistema.Api.Services;

// Lee los roles y permisos de un usuario (tablas tblusuariorol, tblrolpermiso)
public class PermisoService
{
    private readonly ComercialContext _db;

    public PermisoService(ComercialContext db) => _db = db;

    // El rol principal (tblusuario.rol) va primero. Si el usuario aún no tiene filas en tblusuariorol,
    // se usa solo su rol principal.
    public async Task<(List<string> Roles, List<string> Permisos)> CargarAsync(
        int usuario, int rolPrincipal, CancellationToken ct = default)
    {
        var roles = await _db.Database.SqlQuery<string>($@"
            select r.nombre as ""Value""
            from tblusuariorol ur
            join tblrol r on r.codigo = ur.rol
            where ur.usuario = {usuario} and r.activo
            order by (ur.rol = {rolPrincipal}) desc, r.codigo").ToListAsync(ct);

        List<string> permisos;
        if (roles.Count > 0)
        {
            permisos = await _db.Database.SqlQuery<string>($@"
                select distinct rp.permiso as ""Value""
                from tblusuariorol ur
                join tblrol r on r.codigo = ur.rol and r.activo
                join tblrolpermiso rp on rp.rol = ur.rol
                where ur.usuario = {usuario}
                order by 1").ToListAsync(ct);
        }
        else
        {
            roles = await _db.Database.SqlQuery<string>($@"
                select nombre as ""Value"" from tblrol where codigo = {rolPrincipal}").ToListAsync(ct);
            permisos = await _db.Database.SqlQuery<string>($@"
                select permiso as ""Value"" from tblrolpermiso where rol = {rolPrincipal} order by 1").ToListAsync(ct);
        }

        return (roles, permisos);
    }
}
