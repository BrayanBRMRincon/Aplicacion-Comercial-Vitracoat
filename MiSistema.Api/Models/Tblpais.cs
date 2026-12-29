using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblpais
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tbldepartamento> Tbldepartamentos { get; set; } = new List<Tbldepartamento>();
}
