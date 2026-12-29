using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblmuestra
{
    public int Codigo { get; set; }

    public DateTime Fecha { get; set; }

    public int Cliente { get; set; }

    public string Nit { get; set; } = null!;

    public string Contacto { get; set; } = null!;

    public string Celular { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string Ciudad { get; set; } = null!;

    public int Asesor { get; set; }

    public int Estado { get; set; }

    public string? Comentariosasesor { get; set; }

    public string? Comentariosoficina { get; set; }

    public string? Comentariosgerencia { get; set; }

    public bool? Generoventa { get; set; }

    public int? Cantidad { get; set; }

    public virtual Tblasesor AsesorNavigation { get; set; } = null!;

    public virtual Tblciudad CiudadNavigation { get; set; } = null!;

    public virtual Tblcliente ClienteNavigation { get; set; } = null!;

    public virtual Tblestadomuestra EstadoNavigation { get; set; } = null!;

    public virtual ICollection<Tbldetallemuestra> Tbldetallemuestras { get; set; } = new List<Tbldetallemuestra>();
}
