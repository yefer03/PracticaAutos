using Microsoft.EntityFrameworkCore;
using PracticaAutos.Data;
using PracticaAutos.Models;
using PracticaAutos.Repository.IRepository;

namespace PracticaAutos.Repository  
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly ApplicationDbContext _context;

        public VehiculoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<bool> ActualizarVehiculo(Vehiculos vehiculo)
        {
            _context.Vehiculos.Update(vehiculo);
            return Guardar();
        }

        public Task<bool> BorrarVehiculo(int vehiculoId)
        {
            var existingVehiculo = _context.Vehiculos.Find(vehiculoId);

            if (existingVehiculo != null)
            {
                _context.Vehiculos.Remove(existingVehiculo);
            }
            return Guardar();
        }

        public Task<bool> CrearVehiculo(Vehiculos vehiculo)
        {
            _context.Vehiculos.Add(vehiculo);
            return Guardar();
        }

        public Task<bool> ExisteVehiculo(int vehiculoId)
        {
            return _context.Vehiculos.AnyAsync(c => c.VehiculoId == vehiculoId);
        }

        public async Task<Vehiculos?> GetVehiculo(int vehiculoId) =>
            await _context.Vehiculos.FindAsync(vehiculoId);

        public async Task<IEnumerable<Vehiculos>> GetVehiculos()
        {
            return await _context.Vehiculos.ToListAsync();
        }

        private async Task<bool> Guardar() => await _context.SaveChangesAsync() > 0;
    }
}