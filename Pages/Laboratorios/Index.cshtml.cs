using Microsoft.AspNetCore.Mvc.RazorPages;
using LabReservasApp.Models;
using LabReservasApp.Services;

namespace LabReservasApp.Pages.Laboratorios
{
    public class IndexModel : PageModel
    {
        private readonly ILaboratorioService _service;

        public IndexModel(ILaboratorioService service)
        {
            _service = service;
        }

        public List<Laboratorio> Laboratorios { get; set; }

        public async Task OnGetAsync()
        {
            Laboratorios = await _service.GetAllAsync();
        }

        public async Task OnPostDeleteAsync(int id)
        {
            await _service.DeleteAsync(id);
            Laboratorios = await _service.GetAllAsync();
        }
    }
}