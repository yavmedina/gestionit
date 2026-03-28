using System.ComponentModel.DataAnnotations;

namespace BWTSistemaGestion.Models.Entities
{
    public class Servidor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Ip { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Funcion { get; set; } = string.Empty;

        public int UbicacionId { get; set; }
        public Ubicacion Ubicacion { get; set; } = null!;

        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;

        [StringLength(100)]
        public string? SistemaOperativo { get; set; }

        [StringLength(100)]
        public string? Procesador { get; set; }

        [StringLength(50)]
        public string? Ram { get; set; }

        [StringLength(100)]
        public string? Disco { get; set; }

        public string? Observaciones { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime FechaModificacion { get; set; } = DateTime.Now;
    }
}
