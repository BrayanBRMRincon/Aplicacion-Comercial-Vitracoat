using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblpedido
{
    public int Codigo { get; set; }

    public DateTime Fecha { get; set; }

    public int Cliente { get; set; }

    public int Asesor { get; set; }

    public string Direccion { get; set; } = null!;

    public string Ciudad { get; set; } = null!;

    public string? Observacionescliente { get; set; }

    public int Estado { get; set; }

    public string? Observacionesasesor { get; set; }

    public string? Observacionesfacturador { get; set; }

    public virtual Tblasesor AsesorNavigation { get; set; } = null!;

    public virtual Tblciudad CiudadNavigation { get; set; } = null!;

    public virtual Tblcliente ClienteNavigation { get; set; } = null!;

    public virtual Tblestadopedido EstadoNavigation { get; set; } = null!;

    public virtual ICollection<Tbldetallepedido> Tbldetallepedidos { get; set; } = new List<Tbldetallepedido>();
}
