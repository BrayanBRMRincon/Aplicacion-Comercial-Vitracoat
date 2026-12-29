using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblcolor
{
    public string Descripcion { get; set; } = null!;

    public int Peso { get; set; }

    public string Codigo { get; set; } = null!;

    public virtual ICollection<Tbldetallemuestra> Tbldetallemuestras { get; set; } = new List<Tbldetallemuestra>();

    public virtual ICollection<Tbldetallepedido> Tbldetallepedidos { get; set; } = new List<Tbldetallepedido>();
}
