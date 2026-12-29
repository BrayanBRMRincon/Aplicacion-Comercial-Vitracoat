namespace MiSistema.Web.Components.Shared;

// Elemento genérico de un catálogo (sirve si el DTO usa Nombre, Descripcion o Nombres/Apellidos)
public class OpcionCat
{
    public int Codigo { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }

    public string Texto =>
        !string.IsNullOrWhiteSpace(Nombre) ? Nombre!
        : !string.IsNullOrWhiteSpace(Descripcion) ? Descripcion!
        : $"{Nombres} {Apellidos}".Trim();
}