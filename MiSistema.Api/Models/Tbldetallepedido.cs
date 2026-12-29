using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tbldetallepedido
{
    public int Codigo { get; set; }

    public int Codigopedido { get; set; }

    public string Color { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public long? Preciocotizacion { get; set; }

    public virtual Tblpedido CodigopedidoNavigation { get; set; } = null!;

    public virtual Tblcolor ColorNavigation { get; set; } = null!;
}
