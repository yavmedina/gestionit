using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class HistorialEquipo
    {
        [Key]
        public int Id { get; set; }

        public int EquipoId { get; set; }
        public Equipo Equipo { get; set; } = null!;

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        public string Descripcion { get; set; } = string.Empty;
    }
}
