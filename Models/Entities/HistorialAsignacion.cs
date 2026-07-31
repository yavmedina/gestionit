using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class HistorialAsignacion
    {
        [Key]
        public int Id { get; set; }

        public int EquipoId { get; set; }
        public Equipo Equipo { get; set; } = null!;

        public int? UsuarioAnteriorId { get; set; }
        public Usuario? UsuarioAnterior { get; set; }

        public int? UsuarioNuevoId { get; set; }
        public Usuario? UsuarioNuevo { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Comentario { get; set; }
    }
}
