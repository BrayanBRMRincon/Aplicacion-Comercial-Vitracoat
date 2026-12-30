using System.Security.Claims;

namespace MiSistema.Api.Services;

// Atajos para saber quién llama a la API y qué puede hacer (los permisos viajan en el token)
public static class UsuarioActualExtensions
{
    public static bool Tiene(this ClaimsPrincipal usuario, string permiso) =>
        usuario.HasClaim("perm", permiso);

    public static bool TieneAlguno(this ClaimsPrincipal usuario, params string[] permisos) =>
        permisos.Any(usuario.Tiene);

    public static int? UsuarioId(this ClaimsPrincipal usuario) =>
        int.TryParse(usuario.FindFirstValue("sub") ?? usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : null;

    public static string NombreUsuario(this ClaimsPrincipal usuario) =>
        usuario.Identity?.Name ?? usuario.FindFirstValue("name") ?? "";
}
