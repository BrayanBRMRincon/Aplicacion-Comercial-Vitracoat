using System.ComponentModel.DataAnnotations;

namespace MiSistema.Shared.Dtos;

public class MuestraDetalleCrearDto
{
    // 0 = línea nueva. Al editar, el código de la línea existente.
    public int Codigo { get; set; }

    // Solo se usa cuando la muestra es en lámina
    public int? Sustrato { get; set; }

    [StringLength(250)]
    public string? DescripcionMuestra { get; set; }

    [Required(ErrorMessage = "Seleccione un color")]
    public string Color { get; set; } = "";

    // Sin typeof(decimal): con la cultura es-CO ese formato falla al validar
    [Range(0.01, 999, ErrorMessage = "La cantidad debe ser mayor que 0")]
    public decimal Cantidad { get; set; }

    public bool Lamina { get; set; }
    public bool Polvo { get; set; }
}

public class MuestraDetalleDto : MuestraDetalleCrearDto
{
    public string? SustratoNombre { get; set; }
    public string ColorDescripcion { get; set; } = "";
}

public class MuestraCrearDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente")]
    public int Cliente { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un asesor")]
    public int Asesor { get; set; }

    [Required(ErrorMessage = "El NIT es obligatorio"), StringLength(15)]
    public string Nit { get; set; } = "";

    [Required(ErrorMessage = "El contacto es obligatorio"), StringLength(70)]
    public string Contacto { get; set; } = "";

    [Required(ErrorMessage = "El celular es obligatorio"), StringLength(30)]
    public string Celular { get; set; } = "";

    [Required(ErrorMessage = "La dirección es obligatoria"), StringLength(100)]
    public string Direccion { get; set; } = "";

    [Required(ErrorMessage = "Seleccione una ciudad")]
    public string Ciudad { get; set; } = "";

    [StringLength(250)] public string? ComentariosAsesor { get; set; }

    [MinLength(1, ErrorMessage = "Agregue al menos una línea")]
    public List<MuestraDetalleCrearDto> Detalles { get; set; } = new();
}

// Lo que completan oficina y gerencia al revisar la muestra
public class MuestraEditarDto : MuestraCrearDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estado")]
    public int Estado { get; set; }

    [StringLength(250)] public string? ComentariosOficina { get; set; }
    [StringLength(250)] public string? ComentariosGerencia { get; set; }

    public bool? GeneroVenta { get; set; }

    [Range(0, int.MaxValue)]
    public int? Cantidad { get; set; }
}

public class MuestraDto
{
    public int Codigo { get; set; }
    public DateTime Fecha { get; set; }
    public int Cliente { get; set; }
    public string ClienteNombre { get; set; } = "";
    public int Asesor { get; set; }
    public string AsesorNombre { get; set; } = "";
    public string Nit { get; set; } = "";
    public string Contacto { get; set; } = "";
    public string Celular { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string CiudadNombre { get; set; } = "";
    public int Estado { get; set; }
    public string EstadoNombre { get; set; } = "";
    public string? ComentariosAsesor { get; set; }
    public string? ComentariosOficina { get; set; }
    public string? ComentariosGerencia { get; set; }
    public bool? GeneroVenta { get; set; }
    public int? Cantidad { get; set; }
    public List<MuestraDetalleDto> Detalles { get; set; } = new();
}

public class EstadoMuestraDto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
}