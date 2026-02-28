using Microsoft.EntityFrameworkCore;
using LabReservasApp.Data;
using LabReservasApp.Models;

namespace LabReservasApp.Services
{
    public class LaboratorioService : ILaboratorioService
    {
        private readonly AppDbContext _context;

        public LaboratorioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Laboratorio>> GetAllAsync()
        {
            return await _context.Laboratorios.ToListAsync();
        }

        public async Task<Laboratorio?> GetByIdAsync(int id)
        {
            return await _context.Laboratorios.FindAsync(id);
        }

        public async Task AddAsync(Laboratorio laboratorio)
        {
            _context.Laboratorios.Add(laboratorio);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Laboratorio laboratorio)
        {
            _context.Laboratorios.Update(laboratorio);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var laboratorio = await _context.Laboratorios.FindAsync(id);
            if (laboratorio != null)
            {
                _context.Laboratorios.Remove(laboratorio);
                await _context.SaveChangesAsync();
            }
        }
    }
}