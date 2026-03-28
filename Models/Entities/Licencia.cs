using System.ComponentModel.DataAnnotations;
using BWTSistemaGestion.Models.Enums;

namespace BWTSistemaGestion.Models.Entities
{
    public class Licencia
    {
        [Key]
        public int Id { get; set; }

        [StringLength(100)]
        public string? PedidoNumero { get; set; }

        public int? ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }

        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;

        public DateTime FechaCompra { get; set; }

        public DateTime? FechaAsignacion { get; set; }

        public int TipoSoftwareId { get; set; }
        public TipoSoftware TipoSoftware { get; set; } = null!;

        [StringLength(100)]
        public string? Version { get; set; }

        [Required]
        [StringLength(500)]
        public string ClaveSerial { get; set; } = string.Empty;

        public TipoLicencia TipoLicencia { get; set; } = TipoLicencia.Perpetua;

        public DateTime? FechaVencimiento { get; set; }

        public EstadoLicencia Estado { get; set; } = EstadoLicencia.Libre;

        [StringLength(200)]
        public string? ReservadaPara { get; set; }

        public int? EquipoId { get; set; }
        public Equipo? Equipo { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime FechaModificacion { get; set; } = DateTime.Now;

        // Relaciones
        public ICollection<EquipoLicencia> EquipoLicencias { get; set; } = new List<EquipoLicencia>();
    }
}