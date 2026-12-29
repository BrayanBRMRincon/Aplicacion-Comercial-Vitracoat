using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblciudad
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Departamento { get; set; } = null!;

    public virtual Tbldepartamento DepartamentoNavigation { get; set; } = null!;

    public virtual ICollection<Tblcliente> Tblclientes { get; set; } = new List<Tblcliente>();

    public virtual ICollection<Tblmuestra> Tblmuestras { get; set; } = new List<Tblmuestra>();

    public virtual ICollection<Tblpedido> Tblpedidos { get; set; } = new List<Tblpedido>();
}
