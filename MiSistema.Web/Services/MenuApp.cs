using MiSistema.Shared.Dtos;

namespace MiSistema.Web.Services;

// Permisos = null significa "todos"; si hay varios, basta con tener uno de ellos
public record ItemMenu(string Ruta, string Icono, string Texto, string[]? Permisos = null);

public static class MenuApp
{
    // El menú se muestra en este orden: primero lo propio, luego las consultas de todos los asesores
    // y al final la administración. Cada opción aparece solo si el usuario tiene alguno de sus permisos.
    public static readonly IReadOnlyList<ItemMenu> Items =
    [
        // ---- Mi trabajo ----
        new("clientes",             "bi-person-fill",      "Clientes",             [PermisoDto.ClientesVerPropios, PermisoDto.ClientesVerTodos]),
        new("mis-pedidos",          "bi-truck",            "Mis Pedidos",          [PermisoDto.PedidosCrear]),
        new("mis-muestras",         "bi-briefcase-fill",   "Mis Muestras",         [PermisoDto.MuestrasCrear]),
        new("mis-desarrollos",      "bi-tools",            "Mis Desarrollos",      [PermisoDto.DesarrollosCrear]),
        new("asesorias-tecnicas",   "bi-people-fill",      "Asesorías Técnicas",   [PermisoDto.AsesoriasVerPropias, PermisoDto.AsesoriasVerTodas, PermisoDto.AsesoriasCrear]),
        new("pqrs",                 "bi-envelope-fill",    "Mis PQRS",             [PermisoDto.PqrsCrear]),

        // ---- Consulta de todos los asesores ----
        new("clientes-asesores",    "bi-person-fill",      "Clientes Asesores",    [PermisoDto.ClientesVerTodos]),
        new("pedidos-asesores",     "bi-truck",            "Pedidos Asesores",     [PermisoDto.PedidosVerTodos]),
        new("muestras-asesores",    "bi-briefcase-fill",   "Muestras Asesores",    [PermisoDto.MuestrasVerTodos]),
        new("desarrollos-asesores", "bi-tools",            "Desarrollos Asesores", [PermisoDto.DesarrollosVerTodos]),
        new("pqrs-asesores",        "bi-envelope-fill",    "PQRS Asesores",        [PermisoDto.PqrsRecibir, PermisoDto.PqrsVerTodas]),

        // ---- Administración ----
        new("admin-usuarios",       "bi-shield-lock-fill",  "Usuarios",            [PermisoDto.AdminUsuarios]),
        new("admin-asesores",       "bi-person-badge-fill", "Asesores",            [PermisoDto.AdminAsesores]),
        new("admin-roles",          "bi-key-fill",          "Roles",               [PermisoDto.AdminRoles]),
    ];

    static bool EsAdministrador(SesionDto? sesion) =>
        sesion is not null && sesion.Roles.Any(r => r.Equals("Administrador", StringComparison.OrdinalIgnoreCase));

    // Al Administrador no le sirve "Mis ...": ve todo, así que se muestra "Pedidos", "Muestras", etc.
    static string Nombre(ItemMenu item, SesionDto? sesion) =>
        EsAdministrador(sesion) && item.Texto.StartsWith("Mis ") ? item.Texto[4..] : item.Texto;

    // Opciones que puede ver el usuario según los permisos de todos sus roles
    public static IEnumerable<ItemMenu> Visibles(SesionDto? sesion) =>
        Items
            .Where(i => i.Permisos is null || (sesion is not null && i.Permisos.Any(sesion.Permisos.Contains)))
            .Select(i => i with { Texto = Nombre(i, sesion) });

    // Título según la ruta; "clientes/nuevo" y "clientes/5" también dan "Clientes"
    public static string Titulo(string rutaRelativa, SesionDto? sesion = null)
    {
        var ruta = rutaRelativa.Split('?', '#')[0].Trim('/').Split('/')[0];
        if (ruta == "") ruta = "clientes";

        // Las pantallas de detalle usan una ruta distinta a la del menú
        if (ruta == "pedidos") return "Pedidos";
        if (ruta == "muestras") return "Muestras";
        if (ruta == "desarrollos") return "Desarrollos";

        var item = Items.FirstOrDefault(i => i.Ruta == ruta);
        return item is null ? "Inicio" : Nombre(item, sesion);
    }
}