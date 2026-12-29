using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tblasesor
{
    public int Codigo { get; set; }

    public string Correo { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Celular { get; set; } = null!;

    public virtual ICollection<Tblcliente> Tblclientes { get; set; } = new List<Tblcliente>();

    public virtual ICollection<Tbldesarrollo> Tbldesarrollos { get; set; } = new List<Tbldesarrollo>();

    public virtual ICollection<Tblmuestra> Tblmuestras { get; set; } = new List<Tblmuestra>();

    public virtual ICollection<Tblpedido> Tblpedidos { get; set; } = new List<Tblpedido>();

    public virtual ICollection<Tblusuario> Tblusuarios { get; set; } = new List<Tblusuario>();
}
