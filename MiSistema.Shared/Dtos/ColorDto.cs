using System.ComponentModel.DataAnnotations;

namespace MiSistema.Shared.Dtos;

public class ColorEditarDto
{
    [Required(ErrorMessage = "La descripción es obligatoria"), StringLength(100)]
    public string Descripcion { get; set; } = "";

    [Range(0, int.MaxValue, ErrorMessage = "El peso no puede ser negativo")]
    public int Peso { get; set; }
}

public class ColorDto : ColorEditarDto
{
    [Required(ErrorMessage = "El código es obligatorio"), StringLength(20)]
    public string Codigo { get; set; } = "";
}