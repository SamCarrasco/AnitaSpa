using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AnitaSpa.Models;

public partial class AnitaSpaDbContext : DbContext
{
    public AnitaSpaDbContext()
    {
    }

    public AnitaSpaDbContext(DbContextOptions<AnitaSpaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Citum> Cita { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Compra> Compras { get; set; }

    public virtual DbSet<Distribucionpunto> Distribucionpuntos { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<Horadoctor> Horadoctors { get; set; }

    public virtual DbSet<Horario> Horarios { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<Paqueteofertapunto> Paqueteofertapuntos { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<Tiposervicio> Tiposervicios { get; set; }

    public virtual DbSet<Tratamiento> Tratamientos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-S; Database=AnitaSpaDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Citum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__cita__3213E83FA8997612");

            entity.ToTable("cita");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("fecha_hora");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdDoctor).HasColumnName("id_doctor");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__cita__id_cliente__5FB337D6");

            entity.HasOne(d => d.IdDoctorNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdDoctor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__cita__id_doctor__60A75C0F");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__cliente__3213E83FDEEF6360");

            entity.ToTable("cliente");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.FechaNac)
                .HasColumnType("datetime")
                .HasColumnName("fecha_nac");
            entity.Property(e => e.StockPuntos)
                .HasColumnType("numeric(10, 0)")
                .HasColumnName("stockPuntos");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Cliente)
                .HasForeignKey<Cliente>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__cliente__id__47DBAE45");
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__compra__3213E83FC7360A81");

            entity.ToTable("compra");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CantidadPuntos)
                .HasColumnType("numeric(10, 0)")
                .HasColumnName("cantidadPuntos");
            entity.Property(e => e.Comprobante)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("comprobante");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdPaquetesofertapuntos).HasColumnName("id_paquetesofertapuntos");
            entity.Property(e => e.IdPersonal).HasColumnName("id_personal");
            entity.Property(e => e.Precio)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("precio");
            entity.Property(e => e.PuntosCompartir)
                .HasColumnType("numeric(10, 0)")
                .HasColumnName("puntosCompartir");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Compras)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__compra__id_clien__571DF1D5");

            entity.HasOne(d => d.IdPaquetesofertapuntosNavigation).WithMany(p => p.Compras)
                .HasForeignKey(d => d.IdPaquetesofertapuntos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__compra__id_paque__5629CD9C");

            entity.HasOne(d => d.IdPersonalNavigation).WithMany(p => p.Compras)
                .HasForeignKey(d => d.IdPersonal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__compra__id_perso__5812160E");
        });

        modelBuilder.Entity<Distribucionpunto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__distribu__3213E83F1E189EF1");

            entity.ToTable("distribucionpuntos");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("fecha_hora");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdCompra).HasColumnName("id_compra");
            entity.Property(e => e.Puntos)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("puntos");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Distribucionpunto)
                .HasForeignKey<Distribucionpunto>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__distribucion__id__5BE2A6F2");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__doctor__3213E83F6C8C229C");

            entity.ToTable("doctor");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.NroMedico)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nroMedico");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Doctor)
                .HasForeignKey<Doctor>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__doctor__id__4D94879B");
        });

        modelBuilder.Entity<Horadoctor>(entity =>
        {
            entity.HasKey(e => new { e.IdHorario, e.IdDoctor, e.IdDia }).HasName("PK__horadoct__A11B0D5AA4DD4EFF");

            entity.ToTable("horadoctor");

            entity.Property(e => e.IdHorario).HasColumnName("id_horario");
            entity.Property(e => e.IdDoctor).HasColumnName("id_doctor");
            entity.Property(e => e.IdDia).HasColumnName("id_dia");

            entity.HasOne(d => d.IdDoctorNavigation).WithMany(p => p.Horadoctors)
                .HasForeignKey(d => d.IdDoctor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__horadocto__id_do__5165187F");

            entity.HasOne(d => d.IdHorarioNavigation).WithMany(p => p.Horadoctors)
                .HasForeignKey(d => d.IdHorario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__horadocto__id_ho__5070F446");
        });

        modelBuilder.Entity<Horario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__horario__3213E83F9E305AAD");

            entity.ToTable("horario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.Horafin).HasColumnName("horafin");
            entity.Property(e => e.Horainicio).HasColumnName("horainicio");
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__logs__3213E83F2341AC72");

            entity.ToTable("logs");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Accion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("accion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.FechaHora)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_hora");
            entity.Property(e => e.TablaAfectada)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tabla_afectada");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Logs)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__logs__usuario_id__6C190EBB");
        });

        modelBuilder.Entity<Paqueteofertapunto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__paqueteo__3213E83F273C057D");

            entity.ToTable("paqueteofertapuntos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cantidadpuntos)
                .HasColumnType("numeric(10, 0)")
                .HasColumnName("cantidadpuntos");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Precio)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("precio");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__persona__3213E83F55CA3066");

            entity.ToTable("persona");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApMaterno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ap_materno");
            entity.Property(e => e.ApPaterno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ap_paterno");
            entity.Property(e => e.Celular)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("celular");
            entity.Property(e => e.Direccion)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Genero)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("genero");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Tipopersona)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tipopersona");
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__personal__3213E83F00453D1E");

            entity.ToTable("personal");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Personal)
                .HasForeignKey<Personal>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__personal__id__4AB81AF0");
        });

        modelBuilder.Entity<Tiposervicio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tiposerv__3213E83F67834269");

            entity.ToTable("tiposervicio");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Costopuntos)
                .HasColumnType("numeric(10, 0)")
                .HasColumnName("costopuntos");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Tratamiento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tratamie__3213E83FA37DF859");

            entity.ToTable("tratamiento");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CostoPuntosFinal)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("costoPuntosFinal");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("fecha_hora");
            entity.Property(e => e.IdCita).HasColumnName("id_cita");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdDoctor).HasColumnName("id_doctor");
            entity.Property(e => e.IdTiposServicio).HasColumnName("id_tiposServicio");

            entity.HasOne(d => d.IdCitaNavigation).WithMany(p => p.Tratamientos)
                .HasForeignKey(d => d.IdCita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tratamien__id_ci__66603565");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Tratamientos)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tratamien__id_cl__6477ECF3");

            entity.HasOne(d => d.IdDoctorNavigation).WithMany(p => p.Tratamientos)
                .HasForeignKey(d => d.IdDoctor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tratamien__id_do__656C112C");

            entity.HasOne(d => d.IdTiposServicioNavigation).WithMany(p => p.Tratamientos)
                .HasForeignKey(d => d.IdTiposServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tratamien__id_ti__6754599E");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__usuario__3213E83F97657680");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Login, "UQ__usuario__7838F272E3AC4880").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
            entity.Property(e => e.Login)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Rol)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("rol");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Usuario)
                .HasForeignKey<Usuario>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__usuario__id__44FF419A");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
