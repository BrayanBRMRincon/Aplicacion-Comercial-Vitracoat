namespace MiSistema.Shared.Dtos;

public class CategoriaSeguimientoDto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
}

public class SeguimientoClienteDto
{
    public int Codigo { get; set; }
    public int Cliente { get; set; }
    public DateTime Fecha { get; set; }
    public int? Categoria { get; set; }
    public string? CategoriaNombre { get; set; }
    public string Comentarios { get; set; } = "";
    public string? UsuarioNombre { get; set; }
    public DateTime Creado { get; set; }
}

public class SeguimientoCrearDto
{
    public DateTime Fecha { get; set; } = DateTime.Today;
    public int? Categoria { get; set; }
    public string Comentarios { get; set; } = "";
}