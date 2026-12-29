using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblpai
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tbldepartamento> Tbldepartamentos { get; set; } = new List<Tbldepartamento>();
}
