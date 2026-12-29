using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblestadomuestra
{
    public int Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tblmuestra> Tblmuestras { get; set; } = new List<Tblmuestra>();
}
