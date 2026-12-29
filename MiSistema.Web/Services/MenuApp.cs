using MiSistema.Shared.Dtos;

namespace MiSistema.Web.Services;

// Permitidos = null significa "todos los roles"
public record ItemMenu(string Ruta, string Icono, string Texto, string[]? Permitidos = null);

public static class MenuApp
{
    private static readonly string[] Internos =
        [Roles.Administrador, Roles.Gerencia, Roles.Oficina, Roles.Facturador];

    private static readonly string[] Supervisores =
        [Roles.Administrador, Roles.Gerencia, Roles.Oficina];

    // Facturador también consulta muestras y desarrollos de los asesores
    private static readonly string[] ConsultaAsesores =
        [Roles.Administrador, Roles.Gerencia, Roles.Oficina, Roles.Facturador];

    // Producción solo consulta las muestras y los desarrollos de los asesores
    private static readonly string[] ConsultaProduccion =
        [Roles.Administrador, Roles.Gerencia, Roles.Oficina, Roles.Facturador, Roles.Produccion];

    // Todos los roles menos Producción (por ahora Producción solo ve muestras y desarrollos de los asesores)
    private static readonly string[] SinProduccion =
        [Roles.Asesor, Roles.AsesorTecnico, Roles.Administrador, Roles.Gerencia, Roles.Oficina, Roles.Facturador];

    // Quienes venden: montan pedidos, muestras y desarrollos
    private static readonly string[] Comerciales =
        [Roles.Asesor, Roles.AsesorTecnico, Roles.Administrador, Roles.Facturador];

    // Informes de asesoría técnica: los monta el asesor técnico; el asesor comercial y Gerencia los consultan y comentan
    private static readonly string[] Asesorias =
        [Roles.Asesor, Roles.AsesorTecnico, Roles.Administrador, Roles.Gerencia];

    // PQRS: las montan los comerciales (y Administrador); las atienden las áreas asignadas, Administrador y Gerencia.
    // Quién ve cuáles lo decide la API (tabla tblmotivopqrsusuario), el menú solo muestra la entrada.
    private static readonly string[] PqrsMontan =
        [Roles.Asesor, Roles.AsesorTecnico, Roles.Administrador, Roles.Facturador];

    private static readonly string[] PqrsRecibidas =
        [Roles.Administrador, Roles.Gerencia, Roles.Oficina, Roles.Facturador, Roles.Produccion];

    public static readonly IReadOnlyList<ItemMenu> Items =
    [
        new("clientes",             "bi-person-fill",      "Clientes",            SinProduccion),
        new("clientes-asesores",    "bi-person-fill",      "Clientes Asesores",    ConsultaAsesores),
        new("mis-pedidos",          "bi-truck",            "Mis Pedidos",          Comerciales),
        new("pedidos-asesores",     "bi-truck",            "Pedidos Asesores",     Internos),
        new("mis-muestras",         "bi-briefcase-fill",   "Mis Muestras",         Comerciales),
        new("muestras-asesores",    "bi-briefcase-fill",   "Muestras Asesores",    ConsultaProduccion),
        new("mis-desarrollos",      "bi-tools",            "Mis Desarrollos",      Comerciales),
        new("desarrollos-asesores", "bi-tools",            "Desarrollos Asesores", ConsultaProduccion),
        new("asesorias-tecnicas",   "bi-people-fill",      "Asesorías Técnicas",   Asesorias),
        new("pqrs",                 "bi-envelope-fill",    "Mis PQRS",             PqrsMontan),
        new("pqrs-asesores",        "bi-envelope-fill",    "PQRS Asesores",        PqrsRecibidas),
        new("usuarios",             "bi-shield-lock-fill", "Usuarios",             [Roles.Administrador]),
    ];

    // Opciones que puede ver un rol
    public static IEnumerable<ItemMenu> Visibles(string? rol) =>
        Items.Where(i => i.Permitidos is null || (rol is not null && i.Permitidos.Contains(rol)));

    // Título según la ruta; "clientes/nuevo" y "clientes/5" también dan "Clientes"
    public static string Titulo(string rutaRelativa)
    {
        var ruta = rutaRelativa.Split('?', '#')[0].Trim('/').Split('/')[0];
        if (ruta == "") ruta = "clientes";

        // Las pantallas de detalle usan una ruta distinta a la del menú
        if (ruta == "pedidos") return "Pedidos";
        if (ruta == "muestras") return "Muestras";
        if (ruta == "desarrollos") return "Desarrollos";

        return Items.FirstOrDefault(i => i.Ruta == ruta)?.Texto ?? "Inicio";
    }
}