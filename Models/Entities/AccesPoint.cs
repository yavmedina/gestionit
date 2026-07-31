using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class AccesPoint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Modelo { get; set; }

        [StringLength(50)]
        public string? MacAddress { get; set; }

        [StringLength(50)]
        public string? IP { get; set; }
    }
}
