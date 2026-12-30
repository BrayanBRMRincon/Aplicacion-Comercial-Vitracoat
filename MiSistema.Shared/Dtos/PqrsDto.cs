namespace MiSistema.Shared.Dtos;

public class MotivoPqrsDto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public bool PideDatosCalidad { get; set; }
}

public class TipoSolicitudPqrsDto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
}

public class PqrsOpcionesDto
{
    public List<MotivoPqrsDto> Motivos { get; set; } = new();
    public List<TipoSolicitudPqrsDto> Tipos { get; set; } = new();
}

// Lo que se ve en la lista y en el detalle
public class PqrsDto
{
    public int Codigo { get; set; }
    public DateTime Fecha { get; set; }
    public int Asesor { get; set; }
    public string AsesorNombre { get; set; } = "";
    public int Cliente { get; set; }
    public string ClienteNombre { get; set; } = "";
    public string Nit { get; set; } = "";
    public string? Ciudad { get; set; }
    public string? CiudadNombre { get; set; }
    public string Contacto { get; set; } = "";
    public string Cargo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public int Motivo { get; set; }
    public string MotivoNombre { get; set; } = "";
    public bool PideDatosCalidad { get; set; }
    public int TipoSolicitud { get; set; }
    public string TipoNombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public bool TieneAdjunto { get; set; }
    public string? AdjuntoNombre { get; set; }
    public string Estado { get; set; } = "Abierto";
    public string? Referencia { get; set; }
    public string? CodigoProducto { get; set; }
    public string? Lote { get; set; }
    public decimal? Cantidad { get; set; }
    public string? Respuesta { get; set; }
    public string? Respondio { get; set; }
    public string? ComentariosGerencia { get; set; }
    public DateTime? Cerrado { get; set; }
    public string? UsuarioNombre { get; set; }
    public DateTime Creado { get; set; }
    public bool PuedeResponder { get; set; }   // la API lo calcula según quien consulta
}

// Lo que envía la web para crear una PQRS (el PDF viaja dentro de la petición)
public class PqrsCrearDto
{
    public int Asesor { get; set; }
    public int Cliente { get; set; }
    public string? CiudadNombre { get; set; }
    public string Contacto { get; set; } = "";
    public string Cargo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public int Motivo { get; set; }
    public int TipoSolicitud { get; set; }
    public string Descripcion { get; set; } = "";
    public string AdjuntoNombre { get; set; } = "";
    public byte[]? Adjunto { get; set; }
    // Solo cuando el motivo pide datos de calidad
    public string? Referencia { get; set; }
    public string? CodigoProducto { get; set; }
    public string? Lote { get; set; }
    public decimal? Cantidad { get; set; }
}

// Respuesta del área encargada y cambio de estado
public class PqrsRespuestaDto
{
    public string? Respuesta { get; set; }
    public string Estado { get; set; } = "Abierto";   // "Abierto" o "Cerrado"
}

// Comentario de Gerencia sobre una PQRS (no modifica la respuesta ni el estado)
public class PqrsComentarioDto
{
    public string? Comentario { get; set; }
}
