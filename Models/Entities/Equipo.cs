using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class Equipo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(50)]
        public string? EtiquetaInterna { get; set; }

        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int? Usuario2Id { get; set; }
        public Usuario? Usuario2 { get; set; }

        public int UbicacionId { get; set; }
        public Ubicacion Ubicacion { get; set; } = null!;

        [StringLength(100)]
        public string? Marca { get; set; }

        [StringLength(100)]
        public string? Modelo { get; set; }

        [StringLength(100)]
        public string? NumeroSerie { get; set; }

        [StringLength(50)]
        public string? MacWifi { get; set; }

        [StringLength(100)]
        public string? Procesador { get; set; }

        [StringLength(50)]
        public string? Ram { get; set; }

        [StringLength(100)]
        public string? Disco { get; set; }

        public bool BackupAzure { get; set; } = false;

        public int? ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }

        public DateTime? FechaCompra { get; set; }

        public string? Observaciones { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime FechaModificacion { get; set; } = DateTime.Now;

        // Relaciones
        public ICollection<EquipoLicencia> EquipoLicencias { get; set; } = new List<EquipoLicencia>();
        public ICollection<HistorialEquipo> Historial { get; set; } = new List<HistorialEquipo>();
        public ICollection<HistorialAsignacion> HistorialAsignaciones { get; set; } = new List<HistorialAsignacion>();
    }
}
