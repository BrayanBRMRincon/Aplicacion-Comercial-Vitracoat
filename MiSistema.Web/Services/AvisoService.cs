namespace MiSistema.Web.Services;

public enum TipoAviso { Exito, Error }

public record MensajeAviso(Guid Id, TipoAviso Tipo, string Texto);

// Mensajes emergentes (guardado correcto, errores...). Un servicio por sesión de usuario.
public class AvisoService
{
    private readonly List<MensajeAviso> _lista = new();
    private readonly object _candado = new();

    public event Action? Cambio;

    public IReadOnlyList<MensajeAviso> Lista
    {
        get { lock (_candado) return _lista.ToList(); }
    }

    public void Exito(string texto) => Agregar(TipoAviso.Exito, texto, 4000);

    public void Error(string texto) => Agregar(TipoAviso.Error, texto, 8000);

    public void Quitar(Guid id)
    {
        lock (_candado) _lista.RemoveAll(a => a.Id == id);
        Cambio?.Invoke();
    }

    private void Agregar(TipoAviso tipo, string texto, int milisegundos)
    {
        var aviso = new MensajeAviso(Guid.NewGuid(), tipo, texto);
        lock (_candado) _lista.Add(aviso);
        Cambio?.Invoke();

        // Se cierra solo pasado un tiempo
        _ = Task.Delay(milisegundos).ContinueWith(_ => Quitar(aviso.Id));
    }
}