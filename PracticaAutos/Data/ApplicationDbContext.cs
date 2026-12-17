
using Microsoft.EntityFrameworkCore;
using PracticaAutos.Models;

namespace PracticaAutos.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Vendedores> Vendedores { get; set; }
        public DbSet<Vehiculos> Vehiculos { get; set; }
        public DbSet<Ventas> Ventas { get; set; }
        public DbSet<Marcas> Marcas { get; set; }
    }
}
