using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblresistenciasalina
{
    public int Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tbldesarrollo> Tbldesarrollos { get; set; } = new List<Tbldesarrollo>();
}
