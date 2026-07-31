using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class HistorialUsuario
    {
        [Key]
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        public string Descripcion { get; set; } = string.Empty;
    }
}
