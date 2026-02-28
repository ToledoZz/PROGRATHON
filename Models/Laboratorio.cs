using System.ComponentModel.DataAnnotations;

namespace LabReservasApp.Models
{
    public class Laboratorio
    {
        public int LaboratorioId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        public int Capacidad { get; set; }

        [Required]
        [StringLength(150)]
        public string Responsable { get; set; }

        [StringLength(200)]
        public string? Ubicacion { get; set; }
    }
}