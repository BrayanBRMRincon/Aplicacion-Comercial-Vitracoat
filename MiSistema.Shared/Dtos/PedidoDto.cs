using System.ComponentModel.DataAnnotations;

namespace MiSistema.Shared.Dtos;

public class PedidoDetalleCrearDto
{
    [Required(ErrorMessage = "Seleccione un color")]
    public string Color { get; set; } = "";

    [Range(0.01, 999999999, ErrorMessage = "La cantidad debe ser mayor que 0")]
    public decimal Cantidad { get; set; }

    [Range(0, long.MaxValue, ErrorMessage = "El precio no puede ser negativo")]
    public long? PrecioCotizacion { get; set; }
}

public class PedidoDetalleDto : PedidoDetalleCrearDto
{
    public int Codigo { get; set; }
    public string ColorDescripcion { get; set; } = "";
}

public class PedidoCrearDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente")]
    public int Cliente { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un asesor")]
    public int Asesor { get; set; }

    [Required(ErrorMessage = "La dirección es obligatoria"), StringLength(100)]
    public string Direccion { get; set; } = "";

    [Required(ErrorMessage = "Seleccione una ciudad")]
    public string Ciudad { get; set; } = "";

    [StringLength(250)] public string? ObservacionesCliente { get; set; }
    [StringLength(250)] public string? ObservacionesAsesor { get; set; }
    [StringLength(250)] public string? ObservacionesFacturador { get; set; }

    [MinLength(1, ErrorMessage = "Agregue al menos un color")]
    public List<PedidoDetalleCrearDto> Detalles { get; set; } = new();
}

public class PedidoEditarDto : PedidoCrearDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estado")]
    public int Estado { get; set; }
}

public class PedidoDto
{
    public int Codigo { get; set; }
    public DateTime Fecha { get; set; }
    public int Cliente { get; set; }
    public string ClienteNombre { get; set; } = "";
    public int Asesor { get; set; }
    public string AsesorNombre { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string CiudadNombre { get; set; } = "";
    public int Estado { get; set; }
    public string EstadoNombre { get; set; } = "";
    public string? ObservacionesCliente { get; set; }
    public string? ObservacionesAsesor { get; set; }
    public string? ObservacionesFacturador { get; set; }
    public List<PedidoDetalleDto> Detalles { get; set; } = new();
}

public class EstadoPedidoDto
{
    public int Codigo { get; set; }
    public string Descripcion { get; set; } = "";
}