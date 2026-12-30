namespace MiSistema.Api.Services;

// Gerencia consulta pedidos, muestras y desarrollos, pero no los modifica.
// Mientras los controladores antiguos no revisan permisos, este filtro rechaza cualquier escritura
// de un usuario con el rol Gerencia que no tenga permiso para crear o gestionar ese módulo.
// (Si además tiene el rol Asesor, por ejemplo, sí puede escribir.) Los comentarios de gerencia se exceptúan.
public class GerenciaSoloConsultaMiddleware
{
    private static readonly (string Ruta, string Modulo)[] Modulos =
    [
        ("/api/pedidos", "pedidos"),
        ("/api/muestras", "muestras"),
        ("/api/desarrollos", "desarrollos"),
    ];

    private readonly RequestDelegate _siguiente;

    public GerenciaSoloConsultaMiddleware(RequestDelegate siguiente) => _siguiente = siguiente;

    public async Task InvokeAsync(HttpContext contexto)
    {
        var metodo = contexto.Request.Method;
        var escribe = HttpMethods.IsPost(metodo) || HttpMethods.IsPut(metodo)
                      || HttpMethods.IsPatch(metodo) || HttpMethods.IsDelete(metodo);

        if (escribe && contexto.User.Identity?.IsAuthenticated == true && contexto.User.HasClaim("role", "Gerencia"))
        {
            var ruta = contexto.Request.Path.Value ?? "";
            var modulo = Modulos.FirstOrDefault(m =>
                ruta.Equals(m.Ruta, StringComparison.OrdinalIgnoreCase)
                || ruta.StartsWith(m.Ruta + "/", StringComparison.OrdinalIgnoreCase));

            if (modulo.Modulo is not null
                && !ruta.EndsWith("/comentario-gerencia", StringComparison.OrdinalIgnoreCase)
                && !contexto.User.HasClaim("perm", modulo.Modulo + ".crear")
                && !contexto.User.HasClaim("perm", modulo.Modulo + ".gestionar"))
            {
                contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
                await contexto.Response.WriteAsJsonAsync(new { error = "Gerencia solo puede consultar este módulo." });
                return;
            }
        }

        await _siguiente(contexto);
    }
}
