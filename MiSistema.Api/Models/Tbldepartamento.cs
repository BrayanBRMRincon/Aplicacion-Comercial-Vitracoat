using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tbldepartamento
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Pais { get; set; } = null!;

    public virtual Tblpai PaisNavigation { get; set; } = null!;

    public virtual ICollection<Tblciudad> Tblciudads { get; set; } = new List<Tblciudad>();
}
