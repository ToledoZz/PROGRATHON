using LabReservasApp.Models;
using LabReservasApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LabReservasApp.Pages.Laboratorios
{
    public class EditModel : PageModel
    {
        private readonly ILaboratorioService _service;

        public EditModel(ILaboratorioService service)
        {
            _service = service;
        }

        [BindProperty]
        public Laboratorio Laboratorio { get; set; } = new Laboratorio();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var laboratorio = await _service.GetByIdAsync(id);

            if (laboratorio == null)
                return RedirectToPage("Index");

            Laboratorio = laboratorio;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _service.UpdateAsync(Laboratorio);

            return RedirectToPage("Index");
        }
    }
}