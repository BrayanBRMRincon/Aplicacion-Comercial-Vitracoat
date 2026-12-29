namespace MiSistema.Web.Services;

public class ApiResultado<T>
{
    public bool Ok { get; init; }
    public T? Datos { get; init; }
    public string? Error { get; init; }
    public int Estado { get; init; }

    public static ApiResultado<T> Correcto(T? datos) => new() { Ok = true, Datos = datos, Estado = 200 };
    public static ApiResultado<T> Fallo(string error, int estado) => new() { Ok = false, Error = error, Estado = estado };
}