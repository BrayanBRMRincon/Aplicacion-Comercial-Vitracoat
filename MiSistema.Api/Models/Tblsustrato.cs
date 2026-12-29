using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblsustrato
{
    public int Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tbldesarrollo> Tbldesarrollos { get; set; } = new List<Tbldesarrollo>();

    public virtual ICollection<Tbldetallemuestra> Tbldetallemuestras { get; set; } = new List<Tbldetallemuestra>();
}
