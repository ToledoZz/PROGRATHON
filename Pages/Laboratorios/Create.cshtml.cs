using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LabReservasApp.Models;
using LabReservasApp.Services;

namespace LabReservasApp.Pages.Laboratorios
{
    public class CreateModel : PageModel
    {
        private readonly ILaboratorioService _service;

        public CreateModel(ILaboratorioService service)
        {
            _service = service;
        }

        [BindProperty]
        public Laboratorio Laboratorio { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _service.AddAsync(Laboratorio);
            return RedirectToPage("Index");
        }
    }
}