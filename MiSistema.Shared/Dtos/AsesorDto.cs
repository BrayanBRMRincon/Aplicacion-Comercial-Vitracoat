using System.ComponentModel.DataAnnotations;

namespace MiSistema.Shared.Dtos;

public class AsesorCrearDto
{
    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no es válido")]
    [StringLength(100)]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Los nombres son obligatorios"), StringLength(70)]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "Los apellidos son obligatorios"), StringLength(70)]
    public string Apellidos { get; set; } = "";

    [Required(ErrorMessage = "El celular es obligatorio")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "El celular debe tener 10 dígitos")]
    public string Celular { get; set; } = "";
}

public class AsesorDto : AsesorCrearDto
{
    public int Codigo { get; set; }
    public string NombreCompleto => $"{Nombres} {Apellidos}";
}