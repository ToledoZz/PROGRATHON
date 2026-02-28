using LabReservasApp.Models;
using LabReservasApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LabReservasApp.Pages.Usuarios
{
    public class EditModel : PageModel
    {
        private readonly IUsuarioService _service;

        public EditModel(IUsuarioService service)
        {
            _service = service;
        }

        [BindProperty]
        public Usuario Usuario { get; set; } = new Usuario();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var usuario = await _service.GetByIdAsync(id);

            if (usuario == null)
                return RedirectToPage("Index");

            Usuario = usuario;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _service.UpdateAsync(Usuario);

            return RedirectToPage("Index");
        }
    }
}