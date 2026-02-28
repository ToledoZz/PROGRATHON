using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LabReservasApp.Models;
using LabReservasApp.Services;
namespace LabReservasApp.Pages.Usuarios
{
 public class CreateModel : PageModel
 {
 private readonly IUsuarioService _service;
 public CreateModel(IUsuarioService service)
 {
 _service = service;
 }
 [BindProperty]
 public Usuario Usuario { get; set; } = new();
 public void OnGet() { }
 public async Task<IActionResult> OnPostAsync()
 {
 if (!ModelState.IsValid)
 return Page();
 await _service.AddAsync(Usuario);
 return RedirectToPage("Index");
 }
 }
}