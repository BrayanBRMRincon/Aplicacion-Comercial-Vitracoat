using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblrol
{
    public int Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tblusuario> Tblusuarios { get; set; } = new List<Tblusuario>();
}
