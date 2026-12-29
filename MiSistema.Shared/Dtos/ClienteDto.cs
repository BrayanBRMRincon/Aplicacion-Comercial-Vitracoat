using System.ComponentModel.DataAnnotations;

namespace MiSistema.Shared.Dtos;

public class ClienteCrearDto
{
    [Required(ErrorMessage = "El NIT es obligatorio"), StringLength(15)]
    public string Nit { get; set; } = "";

    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El contacto es obligatorio"), StringLength(70)]
    public string Contacto { get; set; } = "";

    [Required(ErrorMessage = "El celular es obligatorio"), StringLength(30)]
    public string Celular { get; set; } = "";

    [Required(ErrorMessage = "La dirección es obligatoria"), StringLength(100)]
    public string Direccion { get; set; } = "";

    [Required(ErrorMessage = "Seleccione una ciudad")]
    public string Ciudad { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un asesor")]
    public int Asesor { get; set; }

    [StringLength(250)]
    public string? Observacioncliente { get; set; }
}

public class ClienteDto : ClienteCrearDto
{
    public int Codigo { get; set; }
    public string CiudadNombre { get; set; } = "";
    public string AsesorNombre { get; set; } = "";
}