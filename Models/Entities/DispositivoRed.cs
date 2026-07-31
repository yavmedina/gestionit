using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class DispositivoRed
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Tipo { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Modelo { get; set; }

        [StringLength(50)]
        public string? IP { get; set; }

        [StringLength(100)]
        public string? Usuario { get; set; }

        [StringLength(200)]
        public string? Password { get; set; }

        [StringLength(100)]
        public string? NumeroSerie { get; set; }

        public int? UbicacionId { get; set; }
        public Ubicacion? Ubicacion { get; set; }
    }
}
