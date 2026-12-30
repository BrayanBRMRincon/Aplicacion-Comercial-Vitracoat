namespace MiSistema.Shared.Dtos;

// Claves de los permisos (las mismas de la tabla tblpermiso). Usarlas evita errores de escritura.
public static class PermisoDto
{
    public const string ClientesVerPropios = "clientes.ver_propios";
    public const string ClientesVerTodos = "clientes.ver_todos";
    public const string ClientesCrear = "clientes.crear";

    public const string SeguimientoVerPropios = "seguimiento.ver_propios";
    public const string SeguimientoVerTodos = "seguimiento.ver_todos";
    public const string SeguimientoCrear = "seguimiento.crear";

    public const string PedidosVerPropios = "pedidos.ver_propios";
    public const string PedidosVerTodos = "pedidos.ver_todos";
    public const string PedidosCrear = "pedidos.crear";
    public const string PedidosGestionar = "pedidos.gestionar";

    public const string MuestrasVerPropios = "muestras.ver_propios";
    public const string MuestrasVerTodos = "muestras.ver_todos";
    public const string MuestrasCrear = "muestras.crear";
    public const string MuestrasGestionar = "muestras.gestionar";

    public const string DesarrollosVerPropios = "desarrollos.ver_propios";
    public const string DesarrollosVerTodos = "desarrollos.ver_todos";
    public const string DesarrollosCrear = "desarrollos.crear";
    public const string DesarrollosGestionar = "desarrollos.gestionar";

    public const string AsesoriasVerPropias = "asesorias.ver_propias";
    public const string AsesoriasVerTodas = "asesorias.ver_todas";
    public const string AsesoriasCrear = "asesorias.crear";
    public const string AsesoriasComentar = "asesorias.comentar";

    public const string PqrsCrear = "pqrs.crear";
    public const string PqrsRecibir = "pqrs.recibir";
    public const string PqrsVerTodas = "pqrs.ver_todas";

    public const string CorreoEnviar = "correo.enviar";

    public const string AdminUsuarios = "admin.usuarios";
    public const string AdminAsesores = "admin.asesores";
    public const string AdminRoles = "admin.roles";
}
