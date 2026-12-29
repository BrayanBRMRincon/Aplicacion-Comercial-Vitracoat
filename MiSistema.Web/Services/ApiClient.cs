using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiSistema.Web.Services;

// Único punto de contacto con la API: agrega el token y traduce los errores a un mensaje legible
public class ApiClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly SesionService _sesion;

    public ApiClient(HttpClient http, SesionService sesion)
    {
        _http = http;
        _sesion = sesion;
    }

    public Task<ApiResultado<T>> GetAsync<T>(string url) => EnviarAsync<T>(HttpMethod.Get, url, null);
    public Task<ApiResultado<T>> PostAsync<T>(string url, object cuerpo) => EnviarAsync<T>(HttpMethod.Post, url, cuerpo);
    public Task<ApiResultado<T>> PutAsync<T>(string url, object cuerpo) => EnviarAsync<T>(HttpMethod.Put, url, cuerpo);

    private async Task<ApiResultado<T>> EnviarAsync<T>(HttpMethod metodo, string url, object? cuerpo)
    {
        try
        {
            using var peticion = new HttpRequestMessage(metodo, url);
            if (_sesion.Token is { } token)
                peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (cuerpo is not null)
                peticion.Content = JsonContent.Create(cuerpo, options: Json);

            using var respuesta = await _http.SendAsync(peticion);

            if (respuesta.IsSuccessStatusCode)
            {
                if (respuesta.StatusCode == HttpStatusCode.NoContent)
                    return ApiResultado<T>.Correcto(default);

                var datos = await respuesta.Content.ReadFromJsonAsync<T>(Json);
                return ApiResultado<T>.Correcto(datos);
            }

            // Token vencido o inválido: se cierra la sesión y la app manda al login
            if (respuesta.StatusCode == HttpStatusCode.Unauthorized && _sesion.Token is not null)
            {
                await _sesion.CerrarAsync();
                return ApiResultado<T>.Fallo("Su sesión expiró. Inicie sesión de nuevo.", 401);
            }

            return ApiResultado<T>.Fallo(await LeerErrorAsync(respuesta), (int)respuesta.StatusCode);
        }
        catch (HttpRequestException)
        {
            return ApiResultado<T>.Fallo("No se pudo conectar con el servidor.", 0);
        }
        catch (TaskCanceledException)
        {
            return ApiResultado<T>.Fallo("El servidor tardó demasiado en responder.", 0);
        }
    }

    // La API responde { "error": "..." } o el formato estándar de validación { "errors": {...} }
    private static async Task<string> LeerErrorAsync(HttpResponseMessage respuesta)
    {
        try
        {
            var texto = await respuesta.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(texto);
            var raiz = doc.RootElement;

            if (raiz.ValueKind == JsonValueKind.Object)
            {
                if (raiz.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.String)
                    return error.GetString()!;

                if (raiz.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Object)
                {
                    var mensajes = errores.EnumerateObject()
                        .SelectMany(p => p.Value.EnumerateArray().Select(m => m.GetString()))
                        .Where(m => !string.IsNullOrWhiteSpace(m));
                    var unido = string.Join(" ", mensajes);
                    if (unido.Length > 0) return unido;
                }
            }
        }
        catch (JsonException) { }

        return respuesta.StatusCode switch
        {
            HttpStatusCode.Forbidden => "No tiene permiso para esta acción.",
            HttpStatusCode.NotFound => "No se encontró el registro.",
            _ => $"Error del servidor ({(int)respuesta.StatusCode})."
        };
    }
}