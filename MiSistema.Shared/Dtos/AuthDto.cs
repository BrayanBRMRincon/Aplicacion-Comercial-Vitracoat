using System.ComponentModel.DataAnnotations;

namespace MiSistema.Shared.Dtos;

public class LoginDto
{
    [Required(ErrorMessage = "El correo es obligatorio"), EmailAddress(ErrorMessage = "Correo inválido")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La clave es obligatoria")]
    public string Clave { get; set; } = "";
}

public class SesionDto
{
    public string Token { get; set; } = "";
    public DateTime Expira { get; set; }
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Rol { get; set; } = "";
    public int? Asesor { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<string> Permisos { get; set; } = new();
}

public class CambiarClaveDto
{
    [Required(ErrorMessage = "Escriba su clave actual")]
    public string ClaveActual { get; set; } = "";

    [Required(ErrorMessage = "Escriba la nueva clave"), MinLength(8, ErrorMessage = "Mínimo 8 caracteres")]
    public string ClaveNueva { get; set; } = "";

    [Compare(nameof(ClaveNueva), ErrorMessage = "Las claves no coinciden")]
    public string ConfirmarClave { get; set; } = "";
}

public class RestablecerClaveDto
{
    [Required(ErrorMessage = "Escriba la nueva clave"), MinLength(8, ErrorMessage = "Mínimo 8 caracteres")]
    public string ClaveNueva { get; set; } = "";
}

// ---------- Usuarios ----------
public class UsuarioEditarDto
{
    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = "";

    [Seleccione] public int Rol { get; set; }

    // Obligatorio solo si el rol es Asesor
    public int? Asesor { get; set; }

    public bool Activo { get; set; } = true;
}

public class UsuarioCrearDto : UsuarioEditarDto
{
    [Required(ErrorMessage = "El correo es obligatorio"), EmailAddress(ErrorMessage = "Correo inválido"), StringLength(100)]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La clave es obligatoria"), MinLength(8, ErrorMessage = "Mínimo 8 caracteres")]
    public string Clave { get; set; } = "";
}

public class UsuarioDto : UsuarioEditarDto
{
    public int Codigo { get; set; }
    public string Correo { get; set; } = "";
    public string RolNombre { get; set; } = "";
    public string? AsesorNombre { get; set; }
    public DateTime Creado { get; set; }
}