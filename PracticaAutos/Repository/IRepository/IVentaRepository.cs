using PracticaAutos.Models;

namespace PracticaAutos.Repository.IRepository;

public interface IVentaRepository
{
    Task<IEnumerable<Ventas>> GetVentas();
    Task<Ventas?> GetVenta(int ventaId);
    Task<bool> ExisteVehiculo(int vehiculoId);
    Task<bool> ExisteCliente(int clienteId);
    Task<bool> VehiculoYaVendido(int vehiculoId, int? excluirVentaId = null);
    Task<bool> CrearVenta(Ventas venta);
    Task<bool> ActualizarVenta(Ventas venta);
    Task<bool> BorrarVenta(Ventas venta);
}
