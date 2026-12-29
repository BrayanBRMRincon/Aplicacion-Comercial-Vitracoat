namespace MiSistema.Shared.Dtos;

// Lo que se ve en la lista y en el detalle de un informe
public class AsesoriaTecnicaDto
{
    public int Codigo { get; set; }
    public DateTime Fecha { get; set; }
    public int Asesor { get; set; }
    public string AsesorNombre { get; set; } = "";
    public int Cliente { get; set; }
    public string ClienteNombre { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string CiudadNombre { get; set; } = "";
    public string CorreoCliente { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool TieneInforme { get; set; }
    public string? InformeNombre { get; set; }
    public string? Comentarios { get; set; }           // comentarios del asesor técnico
    public string? ComentariosAsesor { get; set; }     // comentarios del asesor comercial
    public string? ComentariosGerencia { get; set; }
    public string? UsuarioNombre { get; set; }
    public DateTime Creado { get; set; }
}

// Lo que envía la web para crear un informe (el PDF viaja dentro de la petición)
public class AsesoriaTecnicaCrearDto
{
    public DateTime Fecha { get; set; } = DateTime.Today;
    public int Asesor { get; set; }
    public int Cliente { get; set; }
    public string ClienteNombre { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string CiudadNombre { get; set; } = "";
    public string CorreoCliente { get; set; } = "";
    public string? Descripcion { get; set; }
    public string? Comentarios { get; set; }
    public string InformeNombre { get; set; } = "";
    public byte[]? Informe { get; set; }
}

public class ArchivoDescargaDto
{
    public string Nombre { get; set; } = "";
    public byte[] Contenido { get; set; } = Array.Empty<byte>();
}

// Comentario que dejan el asesor comercial o gerencia sobre un informe ya guardado
public class ComentarioAsesoriaDto
{
    public string? Comentario { get; set; }
}
