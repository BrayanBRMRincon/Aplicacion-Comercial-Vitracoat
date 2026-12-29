using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tbldetallemuestra
{
    public int Codigo { get; set; }

    public int Codigomuestra { get; set; }

    // Solo se usa cuando la muestra es en lámina
    public int? Sustrato { get; set; }

    public string? Descripcionmuestra { get; set; }

    public string Color { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public bool Lamina { get; set; }

    public bool Polvo { get; set; }

    public virtual Tblmuestra CodigomuestraNavigation { get; set; } = null!;

    public virtual Tblcolor ColorNavigation { get; set; } = null!;

    public virtual Tblsustrato? SustratoNavigation { get; set; }
}