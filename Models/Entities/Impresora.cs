using System.ComponentModel.DataAnnotations;

namespace BWTSistemaGestion.Models.Entities
{
    public class Impresora
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Marca { get; set; }

        [StringLength(100)]
        public string? Modelo { get; set; }

        [StringLength(50)]
        public string? Ip { get; set; }

        [StringLength(50)]
        public string? Mac { get; set; }

        [StringLength(200)]
        public string? TonerCompatible { get; set; }

        public int UbicacionId { get; set; }
        public Ubicacion Ubicacion { get; set; } = null!;

        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;

        [StringLength(100)]
        public string? UsuarioWeb { get; set; }

        [StringLength(100)]
        public string? PasswordWeb { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime FechaModificacion { get; set; } = DateTime.Now;
    }
}