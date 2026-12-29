using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblusuario
{
    public int Codigo { get; set; }

    public string Correo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Clavehash { get; set; } = null!;

    public int Rol { get; set; }

    public int? Asesor { get; set; }

    public bool Activo { get; set; }

    public DateTime Creado { get; set; }

    public virtual Tblasesor? AsesorNavigation { get; set; }

    public virtual Tblrol RolNavigation { get; set; } = null!;
}
