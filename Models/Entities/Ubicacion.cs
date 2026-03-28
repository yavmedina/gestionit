using System.ComponentModel.DataAnnotations;

namespace BWTSistemaGestion.Models.Entities
{
    public class Ubicacion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;

        public bool Activo { get; set; } = true;

        // Relaciones
        public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
        public ICollection<Impresora> Impresoras { get; set; } = new List<Impresora>();
        public ICollection<Servidor> Servidores { get; set; } = new List<Servidor>();
    }
}