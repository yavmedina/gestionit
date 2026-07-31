using System.ComponentModel.DataAnnotations;

namespace GestionIT.Models.Entities
{
    public class RedWifi
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string SSID { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Clave { get; set; } = string.Empty;
    }
}
