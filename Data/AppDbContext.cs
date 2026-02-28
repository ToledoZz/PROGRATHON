using Microsoft.EntityFrameworkCore;
using LabReservasApp.Models;

namespace LabReservasApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Laboratorio> Laboratorios { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}