using System.ComponentModel.DataAnnotations;

namespace MiSistema.Shared.Dtos;

// Para los desplegables: valida que se haya escogido una opción
public class SeleccioneAttribute : RangeAttribute
{
    public SeleccioneAttribute() : base(1, int.MaxValue)
    {
        ErrorMessage = "Seleccione una opción";
    }
}

public class DesarrolloCrearDto
{
    [Seleccione] public int Cliente { get; set; }
    [Seleccione] public int Asesor { get; set; }

    [StringLength(15)] public string? Nit { get; set; }

    [Required(ErrorMessage = "El contacto es obligatorio"), StringLength(70)]
    public string Contacto { get; set; } = "";

    [Required(ErrorMessage = "El celular es obligatorio"), StringLength(30)]
    public string Celular { get; set; } = "";

    [Seleccione] public int TipoDesarrollo { get; set; }
    [Seleccione] public int TipoMuestra { get; set; }

    [Required(ErrorMessage = "La información de transporte es obligatoria"), StringLength(100)]
    public string InformacionTransporte { get; set; } = "";

    // Sin typeof(decimal): con la cultura es-CO ese formato falla al validar
    [Range(0, 99999999, ErrorMessage = "Precio inválido")]
    public decimal PrecioObjetivo { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Consumo inválido")]
    public int ConsumoEstimado { get; set; }

    [Required(ErrorMessage = "El nombre del color es obligatorio"), StringLength(100)]
    public string NombreColor { get; set; } = "";

    [Seleccione] public int Sistema { get; set; }
    [Seleccione] public int Acabado { get; set; }
    [Seleccione] public int Sustrato { get; set; }
    [Seleccione] public int Pretratamiento { get; set; }
    [Seleccione] public int MetodoAplicacion { get; set; }
    [Seleccione] public int ModoRecuperacion { get; set; }
    [Seleccione] public int TipoLuz { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Tiempo inválido")]
    public int TiempoCurado { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Temperatura inválida")]
    public int TemperaturaCurado { get; set; }

    [Seleccione] public int Brillo { get; set; }
    [Seleccione] public int Angulo { get; set; }
    [Seleccione] public int Espesor { get; set; }
    [Seleccione] public int Flexibilidad { get; set; }
    [Seleccione] public int ResistenciaSalina { get; set; }
    [Seleccione] public int ResistenciaUv { get; set; }
    [Seleccione] public int ImpactoIndirecto { get; set; }
    [Seleccione] public int Dureza { get; set; }

    [StringLength(250)] public string? ObservacionesAsesor { get; set; }
}

// Lo que se completa al hacer seguimiento al desarrollo
public class DesarrolloEditarDto : DesarrolloCrearDto
{
    [Seleccione] public int Estado { get; set; }
    public bool? GeneroVenta { get; set; }

    [Range(0, 99999999, ErrorMessage = "Cantidad inválida")]
    public decimal? CantidadVendida { get; set; }
}

public class DesarrolloDto : DesarrolloEditarDto
{
    public int Codigo { get; set; }
    public DateTime Fecha { get; set; }
    public string ClienteNombre { get; set; } = "";
    public string AsesorNombre { get; set; } = "";
    public string TipoDesarrolloNombre { get; set; } = "";
    public string TipoMuestraNombre { get; set; } = "";
    public string EstadoNombre { get; set; } = "";
}