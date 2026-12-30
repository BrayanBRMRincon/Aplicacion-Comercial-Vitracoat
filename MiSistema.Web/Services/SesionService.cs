using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MiSistema.Shared.Dtos;

namespace MiSistema.Web.Services;

// Guarda la sesión (cifrada) y le dice a Blazor quién está conectado
public class SesionService : AuthenticationStateProvider
{
    private const string Llave = "sesion";
    private static readonly AuthenticationState Anonimo = new(new ClaimsPrincipal(new ClaimsIdentity()));

    private readonly ProtectedLocalStorage _almacen;
    private SesionDto? _actual;
    private bool _cargada;

    public SesionService(ProtectedLocalStorage almacen) => _almacen = almacen;

    public SesionDto? Actual => _actual;
    public string? Token => _actual?.Token;

    // ¿El usuario tiene este permiso? (la suma de los permisos de todos sus roles)
    public bool Tiene(string permiso) => _actual?.Permisos.Contains(permiso) == true;

    public bool TieneAlguno(params string[] permisos) => permisos.Any(Tiene);

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_cargada)
        {
            try
            {
                var leido = await _almacen.GetAsync<SesionDto>(Llave);
                _actual = leido.Success ? leido.Value : null;
                _cargada = true;
            }
            catch (InvalidOperationException)
            {
                return Anonimo; // el navegador todavía no está listo
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                _actual = null; // dato ilegible: se ignora
                _cargada = true;
            }
        }

        if (_actual is null) return Anonimo;

        // Una sesión guardada antes de existir los permisos no sirve: se pide iniciar sesión de nuevo
        if (_actual.Expira <= DateTime.UtcNow || _actual.Permisos.Count == 0)
        {
            _actual = null;
            await _almacen.DeleteAsync(Llave);
            return Anonimo;
        }

        return new AuthenticationState(CrearUsuario(_actual));
    }

    public async Task IniciarAsync(SesionDto sesion)
    {
        _actual = sesion;
        _cargada = true;
        await _almacen.SetAsync(Llave, sesion);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(CrearUsuario(sesion))));
    }

    public async Task CerrarAsync()
    {
        _actual = null;
        _cargada = true;
        await _almacen.DeleteAsync(Llave);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonimo));
    }

    private static ClaimsPrincipal CrearUsuario(SesionDto s)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, s.Codigo.ToString()),
            new(ClaimTypes.Name, s.Nombre),
            new(ClaimTypes.Email, s.Correo)
        };

        var roles = s.Roles.Count > 0 ? s.Roles : new List<string> { s.Rol };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        if (s.Asesor.HasValue)
            claims.Add(new Claim("asesor", s.Asesor.Value.ToString()));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));
    }
}
