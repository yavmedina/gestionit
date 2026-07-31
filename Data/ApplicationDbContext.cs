using GestionIT.Models.Entities;
using GestionIT.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Ubicacion> Ubicaciones { get; set; }
        public DbSet<Sector> Sectores { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<HistorialUsuario> HistorialUsuario { get; set; }
        public DbSet<UsuarioVPN> UsuariosVPN { get; set; }
        public DbSet<Celular> Celulares { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<TipoSoftware> TiposSoftware { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<HistorialAsignacion> HistorialAsignaciones { get; set; }
        public DbSet<Licencia> Licencias { get; set; }
        public DbSet<EquipoLicencia> EquipoLicencias { get; set; }
        public DbSet<Impresora> Impresoras { get; set; }
        public DbSet<Servidor> Servidores { get; set; }
        public DbSet<RedWifi> RedesWifi { get; set; }
        public DbSet<AccesPoint> AccesPoints { get; set; }
        public DbSet<DispositivoRed> DispositivosRed { get; set; }
        public DbSet<HistorialEquipo> HistorialEquipo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Empresa ──────────────────────────────────────────────
            modelBuilder.Entity<Empresa>(entity =>
            {
                entity.ToTable("Empresas");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.RazonSocial).HasMaxLength(200);
                entity.Property(e => e.Activo).HasDefaultValue(true);
            });

            // ── Ubicacion ─────────────────────────────────────────────
            modelBuilder.Entity<Ubicacion>(entity =>
            {
                entity.ToTable("Ubicaciones");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Activo).HasDefaultValue(true);

                entity.HasOne(u => u.Empresa)
                      .WithMany(e => e.Ubicaciones)
                      .HasForeignKey(u => u.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Sector ────────────────────────────────────────────────
            modelBuilder.Entity<Sector>(entity =>
            {
                entity.ToTable("Sectores");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Activo).HasDefaultValue(true);
            });

            // ── Usuario ───────────────────────────────────────────────
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.NombreCompleto).IsRequired().HasMaxLength(200);
                entity.Property(u => u.Estado).HasConversion<string>().HasDefaultValue(EstadoUsuario.Activo);
                entity.Property(u => u.FechaAlta).HasDefaultValueSql("GETDATE()");
                entity.Ignore(u => u.Activo);
                entity.Ignore(u => u.EnTransicion);

                entity.HasOne(u => u.Sector)
                      .WithMany(s => s.Usuarios)
                      .HasForeignKey(u => u.SectorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── HistorialUsuario ──────────────────────────────────────
            modelBuilder.Entity<HistorialUsuario>(entity =>
            {
                entity.ToTable("HistorialUsuario");
                entity.HasKey(h => h.Id);
                entity.Property(h => h.Fecha).HasDefaultValueSql("GETDATE()");
                entity.Property(h => h.Descripcion).IsRequired();

                entity.HasOne(h => h.Usuario)
                      .WithMany(u => u.Historial)
                      .HasForeignKey(h => h.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── UsuarioVPN ────────────────────────────────────────────
            modelBuilder.Entity<UsuarioVPN>(entity =>
            {
                entity.ToTable("UsuariosVPN");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.NombreCompleto).IsRequired().HasMaxLength(200);
                entity.Property(u => u.UsuarioAD).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Recurso1).IsRequired().HasMaxLength(300);
                entity.Property(u => u.Recurso2).HasMaxLength(300);
                entity.Property(u => u.Recurso3).HasMaxLength(300);
                entity.Property(u => u.FechaAlta).HasDefaultValueSql("GETDATE()");
                entity.Ignore(u => u.Activo);
            });

            // ── Celular ───────────────────────────────────────────────
            modelBuilder.Entity<Celular>(entity =>
            {
                entity.ToTable("Celulares");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Numero).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Operadora).HasMaxLength(50);
                entity.Property(c => c.Activo).HasDefaultValue(true);

                entity.HasOne(c => c.Usuario)
                      .WithMany()
                      .HasForeignKey(c => c.UsuarioId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ── Proveedor ─────────────────────────────────────────────
            modelBuilder.Entity<Proveedor>(entity =>
            {
                entity.ToTable("Proveedores");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Contacto).HasMaxLength(200);
                entity.Property(p => p.Telefono).HasMaxLength(50);
                entity.Property(p => p.Email).HasMaxLength(200);
                entity.Property(p => p.Activo).HasDefaultValue(true);
            });

            // ── TipoSoftware ──────────────────────────────────────────
            modelBuilder.Entity<TipoSoftware>(entity =>
            {
                entity.ToTable("TiposSoftware");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Activo).HasDefaultValue(true);
            });

            // ── Equipo ────────────────────────────────────────────────
            modelBuilder.Entity<Equipo>(entity =>
            {
                entity.ToTable("Equipos");
                entity.HasKey(eq => eq.Id);
                entity.Property(eq => eq.Nombre).IsRequired().HasMaxLength(50);
                entity.Property(eq => eq.EtiquetaInterna).HasMaxLength(50);
                entity.Property(eq => eq.Marca).HasMaxLength(100);
                entity.Property(eq => eq.Modelo).HasMaxLength(100);
                entity.Property(eq => eq.NumeroSerie).HasMaxLength(100);
                entity.Property(eq => eq.MacWifi).HasMaxLength(50);
                entity.Property(eq => eq.Procesador).HasMaxLength(100);
                entity.Property(eq => eq.Ram).HasMaxLength(50);
                entity.Property(eq => eq.Disco).HasMaxLength(100);
                entity.Property(eq => eq.BackupAzure).HasDefaultValue(false);
                entity.Property(eq => eq.FechaCreacion).HasDefaultValueSql("GETDATE()");
                entity.Property(eq => eq.FechaModificacion).HasDefaultValueSql("GETDATE()");

                entity.HasOne(eq => eq.Usuario)
                      .WithMany(u => u.Equipos)
                      .HasForeignKey(eq => eq.UsuarioId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(eq => eq.Usuario2)
                      .WithMany()
                      .HasForeignKey(eq => eq.Usuario2Id)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(eq => eq.Ubicacion)
                      .WithMany(u => u.Equipos)
                      .HasForeignKey(eq => eq.UbicacionId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(eq => eq.Proveedor)
                      .WithMany(p => p.Equipos)
                      .HasForeignKey(eq => eq.ProveedorId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(eq => eq.HistorialAsignaciones)
                      .WithOne(h => h.Equipo)
                      .HasForeignKey(h => h.EquipoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── HistorialAsignacion ───────────────────────────────────
            modelBuilder.Entity<HistorialAsignacion>(entity =>
            {
                entity.ToTable("HistorialAsignaciones");
                entity.HasKey(h => h.Id);
                entity.Property(h => h.Fecha).HasDefaultValueSql("GETDATE()");
                entity.Property(h => h.Comentario).HasMaxLength(500);

                entity.HasOne(h => h.Equipo)
                      .WithMany(e => e.HistorialAsignaciones)
                      .HasForeignKey(h => h.EquipoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(h => h.UsuarioAnterior)
                      .WithMany()
                      .HasForeignKey(h => h.UsuarioAnteriorId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(h => h.UsuarioNuevo)
                      .WithMany()
                      .HasForeignKey(h => h.UsuarioNuevoId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ── Licencia ──────────────────────────────────────────────
            modelBuilder.Entity<Licencia>(entity =>
            {
                entity.ToTable("Licencias");
                entity.HasKey(l => l.Id);
                entity.Property(l => l.ClaveSerial).IsRequired().HasMaxLength(500);
                entity.Property(l => l.PedidoNumero).HasMaxLength(100);
                entity.Property(l => l.Version).HasMaxLength(100);
                entity.Property(l => l.ReservadaPara).HasMaxLength(200);
                entity.Property(l => l.TipoLicencia).HasConversion<string>();
                entity.Property(l => l.Estado).HasConversion<string>();
                entity.Property(l => l.FechaCreacion).HasDefaultValueSql("GETDATE()");
                entity.Property(l => l.FechaModificacion).HasDefaultValueSql("GETDATE()");

                entity.HasOne(l => l.Equipo)
                      .WithMany()
                      .HasForeignKey(l => l.EquipoId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(l => l.TipoSoftware)
                      .WithMany(t => t.Licencias)
                      .HasForeignKey(l => l.TipoSoftwareId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.Proveedor)
                      .WithMany(p => p.Licencias)
                      .HasForeignKey(l => l.ProveedorId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ── EquipoLicencia ────────────────────────────────────────
            modelBuilder.Entity<EquipoLicencia>(entity =>
            {
                entity.ToTable("EquipoLicencias");
                entity.HasKey(el => el.Id);
                entity.Property(el => el.FechaAsignacion).HasDefaultValueSql("GETDATE()");
                entity.Property(el => el.Activo).HasDefaultValue(true);

                entity.HasOne(el => el.Equipo)
                      .WithMany(eq => eq.EquipoLicencias)
                      .HasForeignKey(el => el.EquipoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(el => el.Licencia)
                      .WithMany(l => l.EquipoLicencias)
                      .HasForeignKey(el => el.LicenciaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Impresora ─────────────────────────────────────────────
            modelBuilder.Entity<Impresora>(entity =>
            {
                entity.ToTable("Impresoras");
                entity.HasKey(i => i.Id);
                entity.Property(i => i.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(i => i.Marca).HasMaxLength(100);
                entity.Property(i => i.Modelo).HasMaxLength(100);
                entity.Property(i => i.Ip).HasMaxLength(50);
                entity.Property(i => i.Mac).HasMaxLength(50);
                entity.Property(i => i.TonerCompatible).HasMaxLength(200);
                entity.Property(i => i.UsuarioWeb).HasMaxLength(100);
                entity.Property(i => i.PasswordWeb).HasMaxLength(100);
                entity.Property(i => i.FechaCreacion).HasDefaultValueSql("GETDATE()");
                entity.Property(i => i.FechaModificacion).HasDefaultValueSql("GETDATE()");

                entity.HasOne(i => i.Empresa)
                      .WithMany(e => e.Impresoras)
                      .HasForeignKey(i => i.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.Ubicacion)
                      .WithMany(u => u.Impresoras)
                      .HasForeignKey(i => i.UbicacionId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Servidor ──────────────────────────────────────────────
            modelBuilder.Entity<Servidor>(entity =>
            {
                entity.ToTable("Servidores");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Ip).IsRequired().HasMaxLength(50);
                entity.Property(s => s.Funcion).IsRequired().HasMaxLength(100);
                entity.Property(s => s.SistemaOperativo).HasMaxLength(100);
                entity.Property(s => s.Procesador).HasMaxLength(100);
                entity.Property(s => s.Ram).HasMaxLength(50);
                entity.Property(s => s.Disco).HasMaxLength(100);
                entity.Property(s => s.FechaCreacion).HasDefaultValueSql("GETDATE()");
                entity.Property(s => s.FechaModificacion).HasDefaultValueSql("GETDATE()");

                entity.HasOne(s => s.Empresa)
                      .WithMany(e => e.Servidores)
                      .HasForeignKey(s => s.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Ubicacion)
                      .WithMany(u => u.Servidores)
                      .HasForeignKey(s => s.UbicacionId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RedWifi>(entity => {
                entity.ToTable("RedesWifi");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.SSID).IsRequired().HasMaxLength(100);
                entity.Property(r => r.Clave).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<AccesPoint>(entity => {
                entity.ToTable("AccesPoints");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(a => a.Modelo).HasMaxLength(100);
                entity.Property(a => a.MacAddress).HasMaxLength(50);
                entity.Property(a => a.IP).HasMaxLength(50);
            });

            // ── DispositivoRed ────────────────────────────────────────
            modelBuilder.Entity<DispositivoRed>(entity => {
                entity.ToTable("DispositivosRed");
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Tipo).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Modelo).HasMaxLength(100);
                entity.Property(d => d.IP).HasMaxLength(50);
                entity.Property(d => d.Usuario).HasMaxLength(100);
                entity.Property(d => d.Password).HasMaxLength(200);
                entity.Property(d => d.NumeroSerie).HasMaxLength(100);

                entity.HasOne(d => d.Ubicacion)
                      .WithMany()
                      .HasForeignKey(d => d.UbicacionId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ── HistorialEquipo ───────────────────────────────────────
            modelBuilder.Entity<HistorialEquipo>(entity => {
                entity.ToTable("HistorialEquipo");
                entity.HasKey(h => h.Id);
                entity.Property(h => h.Fecha).HasDefaultValueSql("GETDATE()");
                entity.Property(h => h.Descripcion).IsRequired();

                entity.HasOne(h => h.Equipo)
                      .WithMany(e => e.Historial)
                      .HasForeignKey(h => h.EquipoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
