using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class UsuarioVPN
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string UsuarioAD { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Recurso1 { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Recurso2 { get; set; }

        [StringLength(300)]
        public string? Recurso3 { get; set; }

        public DateTime FechaAlta { get; set; } = DateTime.Now;

        public DateTime? FechaBaja { get; set; }

        public bool Activo => FechaBaja == null;
    }
}
