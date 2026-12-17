using PracticaAutos.Models;

namespace PracticaAutos.Repository.IRepository
{
    public interface IVehiculoRepository
    {
        Task<bool> CrearVehiculo(Vehiculos vehiculo);
        Task<Vehiculos?> GetVehiculo(int vehiculoId);
        Task<IEnumerable<Vehiculos>> GetVehiculos();
        Task<bool> ActualizarVehiculo(Vehiculos vehiculo);
        Task<bool> BorrarVehiculo(int vehiculoId);
        Task<bool> ExisteVehiculo(int vehiculoId);
    }
}
