using LabReservasApp.Models;

namespace LabReservasApp.Services
{
    public interface ILaboratorioService
    {
        Task<List<Laboratorio>> GetAllAsync();
        Task<Laboratorio?> GetByIdAsync(int id);
        Task AddAsync(Laboratorio laboratorio);
        Task UpdateAsync(Laboratorio laboratorio);
        Task DeleteAsync(int id);
    }
}