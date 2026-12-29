using System.ComponentModel.DataAnnotations;

namespace MiSistema.Shared.Dtos;

// ---------- País ----------
public class PaisEditarDto
{
    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = "";
}

public class PaisDto : PaisEditarDto
{
    [Required(ErrorMessage = "El código es obligatorio")]
    [RegularExpression(@"^[A-Za-z]{2}$", ErrorMessage = "El código del país debe tener 2 letras")]
    public string Codigo { get; set; } = "";
}

// ---------- Departamento ----------
public class DepartamentoEditarDto
{
    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "Seleccione un país")]
    public string Pais { get; set; } = "";
}

public class DepartamentoCrearDto : DepartamentoEditarDto
{
    [Required(ErrorMessage = "El código es obligatorio")]
    [RegularExpression(@"^\d{2}$", ErrorMessage = "El código del departamento debe tener 2 dígitos")]
    public string Codigo { get; set; } = "";
}

public class DepartamentoDto : DepartamentoCrearDto
{
    public string PaisNombre { get; set; } = "";
}

// ---------- Ciudad ----------
public class CiudadEditarDto
{
    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "Seleccione un departamento")]
    public string Departamento { get; set; } = "";
}

public class CiudadCrearDto : CiudadEditarDto
{
    [Required(ErrorMessage = "El código es obligatorio")]
    [RegularExpression(@"^\d{5}$", ErrorMessage = "El código de la ciudad debe tener 5 dígitos")]
    public string Codigo { get; set; } = "";
}

public class CiudadDto : CiudadCrearDto
{
    public string DepartamentoNombre { get; set; } = "";
}