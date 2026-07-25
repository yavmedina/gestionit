using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class Celular
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Numero { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Operadora { get; set; }

        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public DateTime? FechaAsignacion { get; set; }

        public DateTime? FechaBaja { get; set; }

        public bool Activo { get; set; } = true;
    }
}
