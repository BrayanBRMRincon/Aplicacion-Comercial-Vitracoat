using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblcliente
{
    public int Codigo { get; set; }

    public string Nit { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Contacto { get; set; } = null!;

    public string Celular { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string Ciudad { get; set; } = null!;

    public int Asesor { get; set; }

    public string? Observacioncliente { get; set; }

    public virtual Tblasesor AsesorNavigation { get; set; } = null!;

    public virtual Tblciudad CiudadNavigation { get; set; } = null!;

    public virtual ICollection<Tbldesarrollo> Tbldesarrollos { get; set; } = new List<Tbldesarrollo>();

    public virtual ICollection<Tblmuestra> Tblmuestras { get; set; } = new List<Tblmuestra>();

    public virtual ICollection<Tblpedido> Tblpedidos { get; set; } = new List<Tblpedido>();
}
