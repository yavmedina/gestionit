using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class TipoSoftware
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        // Relaciones
        public ICollection<Licencia> Licencias { get; set; } = new List<Licencia>();
    }
}