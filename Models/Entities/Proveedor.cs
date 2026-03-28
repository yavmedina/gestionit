using System.ComponentModel.DataAnnotations;

namespace BWTSistemaGestion.Models.Entities
{
    public class Proveedor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Contacto { get; set; }

        [StringLength(50)]
        public string? Telefono { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string? Email { get; set; }

        public bool Activo { get; set; } = true;

        // Relaciones
        public ICollection<Licencia> Licencias { get; set; } = new List<Licencia>();
        public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
    }
}