using System.ComponentModel.DataAnnotations;
namespace LabReservasApp.Models
{
 public class Usuario
 {
 public int UsuarioId { get; set; }
 [Required(ErrorMessage = "El nombre es obligatorio.")]
 [StringLength(150)]
 public string Nombre { get; set; } = string.Empty;
 [Required(ErrorMessage = "El correo es obligatorio.")]
 [StringLength(200)]
 [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
 public string Correo { get; set; } = string.Empty;
 [Required(ErrorMessage = "El tipo es obligatorio.")]
 [StringLength(20)]
 public string Tipo { get; set; } = "Estudiante"; // 'Estudiante' | 'Profesor'
 public DateTime FechaRegistro { get; set; } = DateTime.Now;
 }
}