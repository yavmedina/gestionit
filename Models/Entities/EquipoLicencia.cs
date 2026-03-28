using System.ComponentModel.DataAnnotations;

namespace BWTSistemaGestion.Models.Entities
{
    public class EquipoLicencia
    {
        [Key]
        public int Id { get; set; }

        public int EquipoId { get; set; }
        public Equipo Equipo { get; set; } = null!;

        public int LicenciaId { get; set; }
        public Licencia Licencia { get; set; } = null!;

        public DateTime FechaAsignacion { get; set; } = DateTime.Now;

        public DateTime? FechaDesasignacion { get; set; }

        public bool Activo { get; set; } = true;
    }
}
