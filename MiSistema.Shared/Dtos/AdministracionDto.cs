namespace MiSistema.Shared.Dtos;

// ---- Administración: usuarios, roles y asesores ----

public class AdminItemDto
{
    public int Codigo { get; set; }
    public string Texto { get; set; } = "";
}

public class AdminOpcionesDto
{
    public List<AdminItemDto> Roles { get; set; } = new();
    public List<AdminItemDto> Asesores { get; set; } = new();
}

public class AdminOkDto
{
    public int Codigo { get; set; }
    public string? Mensaje { get; set; }
}

// Usuarios
public class AdminUsuarioDto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public bool Activo { get; set; }
    public int? Asesor { get; set; }
    public string? AsesorNombre { get; set; }
    public DateTime? Creado { get; set; }
    public List<int> Roles { get; set; } = new();
    public string RolesTexto { get; set; } = "";
}

public class AdminUsuarioGuardarDto
{
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public string? Clave { get; set; }          // solo al crear
    public bool Activo { get; set; } = true;
    public int? Asesor { get; set; }
    public List<int> Roles { get; set; } = new();
}

public class AdminClaveDto
{
    public string Clave { get; set; } = "";
}

// Roles
public class AdminRolDto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
    public bool Sistema { get; set; }
    public int Permisos { get; set; }
    public int Usuarios { get; set; }
}

public class AdminPermisoDto
{
    public string Clave { get; set; } = "";
    public string Modulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
}

public class AdminRolDetalleDto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public bool Sistema { get; set; }
    public List<string> Permisos { get; set; } = new();
}

public class AdminRolGuardarDto
{
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public List<string> Permisos { get; set; } = new();
}

// Asesores
public class AdminAsesorDto
{
    public int Codigo { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string? Correo { get; set; }
    public string? Celular { get; set; }
    public int Usuarios { get; set; }
    public int Clientes { get; set; }
}

public class AdminAsesorGuardarDto
{
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string? Correo { get; set; }
    public string? Celular { get; set; }
}
