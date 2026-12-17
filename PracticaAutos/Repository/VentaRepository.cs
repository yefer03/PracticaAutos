using Microsoft.EntityFrameworkCore;
using PracticaAutos.Data;
using PracticaAutos.Models;
using PracticaAutos.Repository.IRepository;

namespace PracticaAutos.Repository;

public class VentaRepository : IVentaRepository
{
    private readonly ApplicationDbContext _context;

    public VentaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Ventas>> GetVentas() =>
        await _context.Ventas.AsNoTracking().OrderBy(v => v.VentaId).ToListAsync();

    public async Task<Ventas?> GetVenta(int ventaId) =>
        await _context.Ventas.FindAsync(ventaId);

    public Task<bool> ExisteVehiculo(int vehiculoId) =>
        _context.Vehiculos.AnyAsync(v => v.VehiculoId == vehiculoId);

    public Task<bool> ExisteCliente(int clienteId) =>
        _context.Clientes.AnyAsync(c => c.ClienteId == clienteId);

    public Task<bool> VehiculoYaVendido(int vehiculoId, int? excluirVentaId = null) =>
        _context.Ventas.AnyAsync(v => v.VehiculoId == vehiculoId && v.VentaId != excluirVentaId);

    public async Task<bool> CrearVenta(Ventas venta)
    {
        _context.Ventas.Add(venta);
        return await Guardar();
    }

    public async Task<bool> ActualizarVenta(Ventas venta)
    {
        _context.Ventas.Update(venta);
        return await Guardar();
    }

    public async Task<bool> BorrarVenta(Ventas venta)
    {
        _context.Ventas.Remove(venta);
        return await Guardar();
    }

    private async Task<bool> Guardar() => await _context.SaveChangesAsync() > 0;
}
