using System;
using System.Collections.Generic;

namespace MiSistema.Api.Models;

public partial class Tbldesarrollo
{
    public int Codigo { get; set; }

    public DateTime Fecha { get; set; }

    public int Asesor { get; set; }

    public int Cliente { get; set; }

    public string? Nit { get; set; }

    public string Contacto { get; set; } = null!;

    public string Celular { get; set; } = null!;

    public int Tipodesarrollo { get; set; }

    public int Tipomuestra { get; set; }

    public string Informaciontransporte { get; set; } = null!;

    public decimal Precioobjetivo { get; set; }

    public int Consumoestimado { get; set; }

    public string Nombrecolor { get; set; } = null!;

    public int Sistema { get; set; }

    public int Acabado { get; set; }

    public int Sustrato { get; set; }

    public int Pretratamiento { get; set; }

    public int Metodoaplicacion { get; set; }

    public int Modorecuperacion { get; set; }

    public int Tipoluz { get; set; }

    public int Tiempocurado { get; set; }

    public int Temperaturacurado { get; set; }

    public int Brillo { get; set; }

    public int Angulo { get; set; }

    public int Espesor { get; set; }

    public int Flexibilidad { get; set; }

    public int Resistenciasalina { get; set; }

    public int Resistenciauv { get; set; }

    public int Impactoindirecto { get; set; }

    public int Dureza { get; set; }

    public int Estadodesarrollo { get; set; }

    public string? Observacionesasesor { get; set; }

    public bool? Generoventa { get; set; }

    public decimal? Cantidadvendida { get; set; }

    public virtual Tblacabado AcabadoNavigation { get; set; } = null!;

    public virtual Tblangulo AnguloNavigation { get; set; } = null!;

    public virtual Tblasesor AsesorNavigation { get; set; } = null!;

    public virtual Tblbrillo BrilloNavigation { get; set; } = null!;

    public virtual Tblcliente ClienteNavigation { get; set; } = null!;

    public virtual Tbldureza DurezaNavigation { get; set; } = null!;

    public virtual Tblespesor EspesorNavigation { get; set; } = null!;

    public virtual Tblestadodesarrollo EstadodesarrolloNavigation { get; set; } = null!;

    public virtual Tblflexibilidad FlexibilidadNavigation { get; set; } = null!;

    public virtual Tblimpactoindirecto ImpactoindirectoNavigation { get; set; } = null!;

    public virtual Tblmetodoaplicacion MetodoaplicacionNavigation { get; set; } = null!;

    public virtual Tblmodorecuperacion ModorecuperacionNavigation { get; set; } = null!;

    public virtual Tblpretratamiento PretratamientoNavigation { get; set; } = null!;

    public virtual Tblresistenciasalina ResistenciasalinaNavigation { get; set; } = null!;

    public virtual Tblresistenciauv ResistenciauvNavigation { get; set; } = null!;

    public virtual Tblsistema SistemaNavigation { get; set; } = null!;

    public virtual Tblsustrato SustratoNavigation { get; set; } = null!;

    public virtual Tbltipodesarrollo TipodesarrolloNavigation { get; set; } = null!;

    public virtual Tbltipoluz TipoluzNavigation { get; set; } = null!;

    public virtual Tbltipomuestra TipomuestraNavigation { get; set; } = null!;
}
