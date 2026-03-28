using System.ComponentModel.DataAnnotations;

namespace BWTSistemaGestion.Models.Entities
{
    public class Empresa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200)]
        public string? RazonSocial { get; set; }

        public bool Activo { get; set; } = true;

        // Relaciones
        public ICollection<Ubicacion> Ubicaciones { get; set; } = new List<Ubicacion>();
        public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
        public ICollection<Impresora> Impresoras { get; set; } = new List<Impresora>();
        public ICollection<Servidor> Servidores { get; set; } = new List<Servidor>();
        public ICollection<Licencia> Licencias { get; set; } = new List<Licencia>();
    }
}