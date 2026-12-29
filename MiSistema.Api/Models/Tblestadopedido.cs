using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblestadopedido
{
    public int Codigo { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Tblpedido> Tblpedidos { get; set; } = new List<Tblpedido>();
}
