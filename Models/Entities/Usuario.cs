using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string NombreCompleto { get; set; } = string.Empty;

        public int SectorId { get; set; }
        public Sector Sector { get; set; } = null!;

        public DateTime FechaAlta { get; set; } = DateTime.Now;

        public DateTime? FechaBaja { get; set; }

        public bool Activo => FechaBaja == null;

        // Relaciones
        public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
    }
}