using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LabReservasApp.Models;
using LabReservasApp.Services;
namespace LabReservasApp.Pages.Usuarios
{
 public class IndexModel : PageModel
 {
 private readonly IUsuarioService _service;
 public IndexModel(IUsuarioService service)
 {
 _service = service;
 }
 public List<Usuario> Usuarios { get; set; } = new();
 public async Task OnGetAsync()
 {
 Usuarios = await _service.GetAllAsync();
 }
 public async Task<IActionResult> OnPostDeleteAsync(int id)
 {
 await _service.DeleteAsync(id);
 return RedirectToPage();
 }
 }
}