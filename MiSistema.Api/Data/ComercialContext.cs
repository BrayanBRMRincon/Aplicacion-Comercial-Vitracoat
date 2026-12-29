using System;
using System.Collections.Generic;
using MiSistema.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MiSistema.Api.Data;

public partial class ComercialContext : DbContext
{
    public ComercialContext()
    {
    }

    public ComercialContext(DbContextOptions<ComercialContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tblacabado> Tblacabados { get; set; }

    public virtual DbSet<Tblangulo> Tblangulos { get; set; }

    public virtual DbSet<Tblasesor> Tblasesors { get; set; }

    public virtual DbSet<Tblbrillo> Tblbrillos { get; set; }

    public virtual DbSet<Tblciudad> Tblciudads { get; set; }

    public virtual DbSet<Tblcliente> Tblclientes { get; set; }

    public virtual DbSet<Tblcolor> Tblcolors { get; set; }

    public virtual DbSet<Tbldepartamento> Tbldepartamentos { get; set; }

    public virtual DbSet<Tbldesarrollo> Tbldesarrollos { get; set; }

    public virtual DbSet<Tbldetallemuestra> Tbldetallemuestras { get; set; }

    public virtual DbSet<Tbldetallepedido> Tbldetallepedidos { get; set; }

    public virtual DbSet<Tbldureza> Tbldurezas { get; set; }

    public virtual DbSet<Tblespesor> Tblespesors { get; set; }

    public virtual DbSet<Tblestadodesarrollo> Tblestadodesarrollos { get; set; }

    public virtual DbSet<Tblestadomuestra> Tblestadomuestras { get; set; }

    public virtual DbSet<Tblestadopedido> Tblestadopedidos { get; set; }

    public virtual DbSet<Tblflexibilidad> Tblflexibilidads { get; set; }

    public virtual DbSet<Tblimpactoindirecto> Tblimpactoindirectos { get; set; }

    public virtual DbSet<Tblmetodoaplicacion> Tblmetodoaplicacions { get; set; }

    public virtual DbSet<Tblmodorecuperacion> Tblmodorecuperacions { get; set; }

    public virtual DbSet<Tblmotivppqr> Tblmotivppqrs { get; set; }

    public virtual DbSet<Tblmuestra> Tblmuestras { get; set; }

    public virtual DbSet<Tblpai> Tblpais { get; set; }

    public virtual DbSet<Tblpedido> Tblpedidos { get; set; }

    public virtual DbSet<Tblpretratamiento> Tblpretratamientos { get; set; }

    public virtual DbSet<Tblresistenciasalina> Tblresistenciasalinas { get; set; }

    public virtual DbSet<Tblresistenciauv> Tblresistenciauvs { get; set; }

    public virtual DbSet<Tblrol> Tblrols { get; set; }

    public virtual DbSet<Tblsistema> Tblsistemas { get; set; }

    public virtual DbSet<Tblsustrato> Tblsustratos { get; set; }

    public virtual DbSet<Tbltipodesarrollo> Tbltipodesarrollos { get; set; }

    public virtual DbSet<Tbltipoluz> Tbltipoluzs { get; set; }

    public virtual DbSet<Tbltipomuestra> Tbltipomuestras { get; set; }

    public virtual DbSet<Tblusuario> Tblusuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Name=ConnectionStrings:Default");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tblacabado>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblacabado_pkey");

            entity.ToTable("tblacabado");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblangulo>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblangulo_pkey");

            entity.ToTable("tblangulo");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblasesor>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblasesor_pkey");

            entity.ToTable("tblasesor");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(70)
                .HasColumnName("apellidos");
            entity.Property(e => e.Celular)
                .HasMaxLength(10)
                .HasColumnName("celular");
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .HasColumnName("correo");
            entity.Property(e => e.Nombres)
                .HasMaxLength(70)
                .HasColumnName("nombres");
        });

        modelBuilder.Entity<Tblbrillo>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblbrillo_pkey");

            entity.ToTable("tblbrillo");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblciudad>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblciudad_pkey");

            entity.ToTable("tblciudad");

            entity.Property(e => e.Codigo)
                .HasMaxLength(5)
                .HasColumnName("codigo");
            entity.Property(e => e.Departamento)
                .HasMaxLength(2)
                .HasColumnName("departamento");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");

            entity.HasOne(d => d.DepartamentoNavigation).WithMany(p => p.Tblciudads)
                .HasForeignKey(d => d.Departamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblciudad_tbldepartamento");
        });

        modelBuilder.Entity<Tblcliente>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblcliente_pkey");

            entity.ToTable("tblcliente");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Asesor).HasColumnName("asesor");
            entity.Property(e => e.Celular)
                .HasMaxLength(30)
                .HasColumnName("celular");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(5)
                .HasColumnName("ciudad");
            entity.Property(e => e.Contacto)
                .HasMaxLength(70)
                .HasColumnName("contacto");
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .HasColumnName("direccion");
            entity.Property(e => e.Nit)
                .HasMaxLength(15)
                .HasColumnName("nit");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Observacioncliente)
                .HasMaxLength(250)
                .HasColumnName("observacioncliente");

            entity.HasOne(d => d.AsesorNavigation).WithMany(p => p.Tblclientes)
                .HasForeignKey(d => d.Asesor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblcliente_tblasesor");

            entity.HasOne(d => d.CiudadNavigation).WithMany(p => p.Tblclientes)
                .HasForeignKey(d => d.Ciudad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblcliente_tblciudad");
        });

        modelBuilder.Entity<Tblcolor>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblcolor_pkey");

            entity.ToTable("tblcolor");

            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .HasColumnName("descripcion");
            entity.Property(e => e.Peso).HasColumnName("peso");
        });

        modelBuilder.Entity<Tbldepartamento>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tbldepartamento_pkey");

            entity.ToTable("tbldepartamento");

            entity.HasIndex(e => e.Pais, "ix_tbldepartamento_pais");

            entity.Property(e => e.Codigo)
                .HasMaxLength(2)
                .HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Pais)
                .HasMaxLength(2)
                .HasColumnName("pais");

            entity.HasOne(d => d.PaisNavigation).WithMany(p => p.Tbldepartamentos)
                .HasForeignKey(d => d.Pais)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldepartamento_tblpais");
        });

        modelBuilder.Entity<Tbldesarrollo>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tbldesarrollo_pkey");

            entity.ToTable("tbldesarrollo");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Acabado).HasColumnName("acabado");
            entity.Property(e => e.Angulo).HasColumnName("angulo");
            entity.Property(e => e.Asesor).HasColumnName("asesor");
            entity.Property(e => e.Brillo).HasColumnName("brillo");
            entity.Property(e => e.Cantidadvendida)
                .HasPrecision(10, 2)
                .HasColumnName("cantidadvendida");
            entity.Property(e => e.Celular)
                .HasMaxLength(30)
                .HasColumnName("celular");
            entity.Property(e => e.Cliente).HasColumnName("cliente");
            entity.Property(e => e.Consumoestimado).HasColumnName("consumoestimado");
            entity.Property(e => e.Contacto)
                .HasMaxLength(70)
                .HasColumnName("contacto");
            entity.Property(e => e.Dureza).HasColumnName("dureza");
            entity.Property(e => e.Espesor).HasColumnName("espesor");
            entity.Property(e => e.Estadodesarrollo)
                .HasDefaultValue(1)
                .HasColumnName("estadodesarrollo");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("LOCALTIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha");
            entity.Property(e => e.Flexibilidad).HasColumnName("flexibilidad");
            entity.Property(e => e.Generoventa).HasColumnName("generoventa");
            entity.Property(e => e.Impactoindirecto).HasColumnName("impactoindirecto");
            entity.Property(e => e.Informaciontransporte)
                .HasMaxLength(100)
                .HasColumnName("informaciontransporte");
            entity.Property(e => e.Metodoaplicacion).HasColumnName("metodoaplicacion");
            entity.Property(e => e.Modorecuperacion).HasColumnName("modorecuperacion");
            entity.Property(e => e.Nit)
                .HasMaxLength(15)
                .HasColumnName("nit");
            entity.Property(e => e.Nombrecolor)
                .HasMaxLength(100)
                .HasColumnName("nombrecolor");
            entity.Property(e => e.Observacionesasesor)
                .HasMaxLength(250)
                .HasColumnName("observacionesasesor");
            entity.Property(e => e.Precioobjetivo)
                .HasPrecision(10, 2)
                .HasColumnName("precioobjetivo");
            entity.Property(e => e.Pretratamiento).HasColumnName("pretratamiento");
            entity.Property(e => e.Resistenciasalina).HasColumnName("resistenciasalina");
            entity.Property(e => e.Resistenciauv).HasColumnName("resistenciauv");
            entity.Property(e => e.Sistema).HasColumnName("sistema");
            entity.Property(e => e.Sustrato).HasColumnName("sustrato");
            entity.Property(e => e.Temperaturacurado).HasColumnName("temperaturacurado");
            entity.Property(e => e.Tiempocurado).HasColumnName("tiempocurado");
            entity.Property(e => e.Tipodesarrollo).HasColumnName("tipodesarrollo");
            entity.Property(e => e.Tipoluz).HasColumnName("tipoluz");
            entity.Property(e => e.Tipomuestra).HasColumnName("tipomuestra");

            entity.HasOne(d => d.AcabadoNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Acabado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblacabado");

            entity.HasOne(d => d.AnguloNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Angulo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblangulo");

            entity.HasOne(d => d.AsesorNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Asesor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblasesor");

            entity.HasOne(d => d.BrilloNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Brillo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblbrillo");

            entity.HasOne(d => d.ClienteNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Cliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblcliente");

            entity.HasOne(d => d.DurezaNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Dureza)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tbldureza");

            entity.HasOne(d => d.EspesorNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Espesor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblespesor");

            entity.HasOne(d => d.EstadodesarrolloNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Estadodesarrollo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblestadodesarrollo");

            entity.HasOne(d => d.FlexibilidadNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Flexibilidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblflexibilidad");

            entity.HasOne(d => d.ImpactoindirectoNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Impactoindirecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblimpactoindirecto");

            entity.HasOne(d => d.MetodoaplicacionNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Metodoaplicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblmetodoaplicacion");

            entity.HasOne(d => d.ModorecuperacionNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Modorecuperacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblmodorecuperacion");

            entity.HasOne(d => d.PretratamientoNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Pretratamiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblpretratamiento");

            entity.HasOne(d => d.ResistenciasalinaNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Resistenciasalina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblresistenciasalina");

            entity.HasOne(d => d.ResistenciauvNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Resistenciauv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblresistenciauv");

            entity.HasOne(d => d.SistemaNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Sistema)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblsistema");

            entity.HasOne(d => d.SustratoNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Sustrato)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tblsustrato");

            entity.HasOne(d => d.TipodesarrolloNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Tipodesarrollo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tbltipodesarrollo");

            entity.HasOne(d => d.TipoluzNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Tipoluz)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tbltipoluz");

            entity.HasOne(d => d.TipomuestraNavigation).WithMany(p => p.Tbldesarrollos)
                .HasForeignKey(d => d.Tipomuestra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldesarrollo_tbltipomuestra");
        });

        modelBuilder.Entity<Tbldetallemuestra>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tbldetallemuestra_pkey");

            entity.ToTable("tbldetallemuestra");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Cantidad)
                .HasPrecision(5, 2)
                .HasColumnName("cantidad");
            entity.Property(e => e.Codigomuestra).HasColumnName("codigomuestra");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .HasColumnName("color");
            entity.Property(e => e.Descripcionmuestra)
                .HasMaxLength(250)
                .HasColumnName("descripcionmuestra");
            entity.Property(e => e.Lamina).HasColumnName("lamina");
            entity.Property(e => e.Polvo).HasColumnName("polvo");
            entity.Property(e => e.Sustrato).HasColumnName("sustrato");

            entity.HasOne(d => d.CodigomuestraNavigation).WithMany(p => p.Tbldetallemuestras)
                .HasForeignKey(d => d.Codigomuestra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldetallemuestra_tblmuestra");

            entity.HasOne(d => d.ColorNavigation).WithMany(p => p.Tbldetallemuestras)
                .HasForeignKey(d => d.Color)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldetallemuestra_tblcolor");

            entity.HasOne(d => d.SustratoNavigation).WithMany(p => p.Tbldetallemuestras)
                .HasForeignKey(d => d.Sustrato)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldetallemuestra_tblsustrato");
        });

        modelBuilder.Entity<Tbldetallepedido>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tbldetallepedido_pkey");

            entity.ToTable("tbldetallepedido");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Cantidad)
                .HasPrecision(10, 2)
                .HasColumnName("cantidad");
            entity.Property(e => e.Codigopedido).HasColumnName("codigopedido");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .HasColumnName("color");
            entity.Property(e => e.Preciocotizacion).HasColumnName("preciocotizacion");

            entity.HasOne(d => d.CodigopedidoNavigation).WithMany(p => p.Tbldetallepedidos)
                .HasForeignKey(d => d.Codigopedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldetallepedido_tblpedido");

            entity.HasOne(d => d.ColorNavigation).WithMany(p => p.Tbldetallepedidos)
                .HasForeignKey(d => d.Color)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tbldetallepedido_tblcolor");
        });

        modelBuilder.Entity<Tbldureza>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tbldureza_pkey");

            entity.ToTable("tbldureza");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblespesor>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblespesor_pkey");

            entity.ToTable("tblespesor");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblestadodesarrollo>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblestadodesarrollo_pkey");

            entity.ToTable("tblestadodesarrollo");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblestadomuestra>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblestadomuestra_pkey");

            entity.ToTable("tblestadomuestra");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblestadopedido>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblestado_pkey");

            entity.ToTable("tblestadopedido");

            entity.HasIndex(e => e.Descripcion, "tblestado_descripcion_key").IsUnique();

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(30)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<Tblflexibilidad>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblflexibilidad_pkey");

            entity.ToTable("tblflexibilidad");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblimpactoindirecto>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblinpactoindirecto_pkey");

            entity.ToTable("tblimpactoindirecto");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblmetodoaplicacion>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblmetodoaplicacion_pkey");

            entity.ToTable("tblmetodoaplicacion");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblmodorecuperacion>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblmodorecuperacion_pkey");

            entity.ToTable("tblmodorecuperacion");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblmotivppqr>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblmotivppqrs_pkey");

            entity.ToTable("tblmotivppqrs");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblmuestra>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblmuestra_pkey");

            entity.ToTable("tblmuestra");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Asesor).HasColumnName("asesor");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Celular)
                .HasMaxLength(30)
                .HasColumnName("celular");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(5)
                .HasColumnName("ciudad");
            entity.Property(e => e.Cliente).HasColumnName("cliente");
            entity.Property(e => e.Comentariosasesor)
                .HasMaxLength(250)
                .HasColumnName("comentariosasesor");
            entity.Property(e => e.Comentariosgerencia)
                .HasMaxLength(250)
                .HasColumnName("comentariosgerencia");
            entity.Property(e => e.Comentariosoficina)
                .HasMaxLength(250)
                .HasColumnName("comentariosoficina");
            entity.Property(e => e.Contacto)
                .HasMaxLength(70)
                .HasColumnName("contacto");
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .HasColumnName("direccion");
            entity.Property(e => e.Estado)
                .HasDefaultValue(1)
                .HasColumnName("estado");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("LOCALTIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha");
            entity.Property(e => e.Generoventa).HasColumnName("generoventa");
            entity.Property(e => e.Nit)
                .HasMaxLength(15)
                .HasColumnName("nit");

            entity.HasOne(d => d.AsesorNavigation).WithMany(p => p.Tblmuestras)
                .HasForeignKey(d => d.Asesor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblmuestra_tblasesor");

            entity.HasOne(d => d.CiudadNavigation).WithMany(p => p.Tblmuestras)
                .HasForeignKey(d => d.Ciudad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblmuestra_tblciudad");

            entity.HasOne(d => d.ClienteNavigation).WithMany(p => p.Tblmuestras)
                .HasForeignKey(d => d.Cliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblmuestra_tblcliente");

            entity.HasOne(d => d.EstadoNavigation).WithMany(p => p.Tblmuestras)
                .HasForeignKey(d => d.Estado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblmuestra_tblestadomuestra");
        });

        modelBuilder.Entity<Tblpai>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblpais_pkey");

            entity.ToTable("tblpais");

            entity.HasIndex(e => e.Nombre, "tblpais_nombre_key").IsUnique();

            entity.Property(e => e.Codigo)
                .HasMaxLength(2)
                .HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblpedido>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblpedido_pkey");

            entity.ToTable("tblpedido");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Asesor).HasColumnName("asesor");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(5)
                .HasColumnName("ciudad");
            entity.Property(e => e.Cliente).HasColumnName("cliente");
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .HasColumnName("direccion");
            entity.Property(e => e.Estado)
                .HasDefaultValue(1)
                .HasColumnName("estado");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("LOCALTIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha");
            entity.Property(e => e.Observacionesasesor)
                .HasMaxLength(250)
                .HasColumnName("observacionesasesor");
            entity.Property(e => e.Observacionescliente)
                .HasMaxLength(250)
                .HasColumnName("observacionescliente");
            entity.Property(e => e.Observacionesfacturador)
                .HasMaxLength(250)
                .HasColumnName("observacionesfacturador");

            entity.HasOne(d => d.AsesorNavigation).WithMany(p => p.Tblpedidos)
                .HasForeignKey(d => d.Asesor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblpedido_tblasesor");

            entity.HasOne(d => d.CiudadNavigation).WithMany(p => p.Tblpedidos)
                .HasForeignKey(d => d.Ciudad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblpedido_tblciudad");

            entity.HasOne(d => d.ClienteNavigation).WithMany(p => p.Tblpedidos)
                .HasForeignKey(d => d.Cliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblpedido_tblcliente");

            entity.HasOne(d => d.EstadoNavigation).WithMany(p => p.Tblpedidos)
                .HasForeignKey(d => d.Estado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblpedido_tblestado");
        });

        modelBuilder.Entity<Tblpretratamiento>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblpretratamiento_pkey");

            entity.ToTable("tblpretratamiento");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblresistenciasalina>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblresistenciasalina_pkey");

            entity.ToTable("tblresistenciasalina");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblresistenciauv>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblresistenciauv_pkey");

            entity.ToTable("tblresistenciauv");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblrol>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblrol_pkey");

            entity.ToTable("tblrol");

            entity.HasIndex(e => e.Nombre, "tblrol_nombre_key").IsUnique();

            entity.Property(e => e.Codigo)
                .ValueGeneratedNever()
                .HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblsistema>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblsistema_pkey");

            entity.ToTable("tblsistema");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblsustrato>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblsustrato_pkey");

            entity.ToTable("tblsustrato");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tbltipodesarrollo>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tbltipodesarrollo_pkey");

            entity.ToTable("tbltipodesarrollo");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tbltipoluz>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tbltipoluz_pkey");

            entity.ToTable("tbltipoluz");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tbltipomuestra>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tbltipomuestra_pkey");

            entity.ToTable("tbltipomuestra");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tblusuario>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("tblusuario_pkey");

            entity.ToTable("tblusuario");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.Asesor).HasColumnName("asesor");
            entity.Property(e => e.Clavehash)
                .HasMaxLength(500)
                .HasColumnName("clavehash");
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .HasColumnName("correo");
            entity.Property(e => e.Creado)
                .HasDefaultValueSql("LOCALTIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("creado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Rol).HasColumnName("rol");

            entity.HasOne(d => d.AsesorNavigation).WithMany(p => p.Tblusuarios)
                .HasForeignKey(d => d.Asesor)
                .HasConstraintName("fk_tblusuario_tblasesor");

            entity.HasOne(d => d.RolNavigation).WithMany(p => p.Tblusuarios)
                .HasForeignKey(d => d.Rol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblusuario_tblrol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}