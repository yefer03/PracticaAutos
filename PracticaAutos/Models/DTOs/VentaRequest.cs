namespace PracticaAutos.Models.DTOs;

public record VentaRequest(int VehiculoId, int ClienteId, decimal PrecioVenta, DateTime? Fecha);

public record VentaResponse(int VentaId, int VehiculoId, int ClienteId, decimal PrecioVenta, DateTime Fecha)
{
    public static VentaResponse DesdeEntidad(Ventas venta) =>
        new(venta.VentaId, venta.VehiculoId, venta.ClienteId, venta.PrecioVenta, venta.Fecha);
}
