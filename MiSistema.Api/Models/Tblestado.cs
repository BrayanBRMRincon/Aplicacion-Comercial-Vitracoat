using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblestado
{
    public int Codigo { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Tblmuestra> Tblmuestras { get; set; } = new List<Tblmuestra>();

    public virtual ICollection<Tblpedido> Tblpedidos { get; set; } = new List<Tblpedido>();
}
