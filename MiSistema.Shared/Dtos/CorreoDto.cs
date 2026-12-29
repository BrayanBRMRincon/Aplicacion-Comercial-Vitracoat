namespace MiSistema.Shared.Dtos;

// Una línea del correo: "Etiqueta: valor"
public class FilaCorreoDto
{
    public string Etiqueta { get; set; } = "";
    public string? Valor { get; set; }
}

// Un bloque del correo (por ejemplo "Datos generales", "Muestra 1")
public class SeccionCorreoDto
{
    public string Titulo { get; set; } = "";
    public List<FilaCorreoDto> Filas { get; set; } = new();
}

// Lo que envía la web a la API para notificar una solicitud por correo
public class EnviarCorreoDto
{
    public List<string> Destinatarios { get; set; } = new();
    public string Asunto { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string? Mensaje { get; set; }
    public List<SeccionCorreoDto> Secciones { get; set; } = new();
}

public class RespuestaCorreoDto
{
    public string Mensaje { get; set; } = "";
}

// Una persona o área a la que se puede notificar (tabla tblcontactocorreo)
public class ContactoCorreoDto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public string? Area { get; set; }
}

// Lo que la web necesita para armar la lista de destinatarios
public class OpcionesCorreoDto
{
    public List<ContactoCorreoDto> Contactos { get; set; } = new();
    public string? NombreAsesor { get; set; }
    public string? CorreoAsesor { get; set; }
}