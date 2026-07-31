using System.ComponentModel.DataAnnotations;
using GestionIT.Models.Enums;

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

        public EstadoUsuario Estado { get; set; } = EstadoUsuario.Activo;

        public DateTime FechaAlta { get; set; } = DateTime.Now;

        public DateTime? FechaBaja { get; set; }

        // Propiedad calculada — no va a BD
        public bool Activo => Estado == EstadoUsuario.Activo;
        public bool EnTransicion => Estado == EstadoUsuario.Transicion;

        // Relaciones
        public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
        public ICollection<HistorialUsuario> Historial { get; set; } = new List<HistorialUsuario>();
    }
}
