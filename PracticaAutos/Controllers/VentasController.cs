using Microsoft.AspNetCore.Mvc;
using PracticaAutos.Models;
using PracticaAutos.Models.DTOs;
using PracticaAutos.Repository.IRepository;

namespace PracticaAutos.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VentasController : ControllerBase
{
    private readonly IVentaRepository _vtrepo;

    public VentasController(IVentaRepository vtrepo)
    {
        _vtrepo = vtrepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VentaResponse>>> GetVentas()
    {
        var ventas = await _vtrepo.GetVentas();
        return Ok(ventas.Select(VentaResponse.DesdeEntidad));
    }

    [HttpGet("{ventaId:int}")]
    public async Task<ActionResult<VentaResponse>> GetVenta(int ventaId)
    {
        var venta = await _vtrepo.GetVenta(ventaId);
        if (venta is null)
            return NotFound();

        return Ok(VentaResponse.DesdeEntidad(venta));
    }

    [HttpPost]
    public async Task<ActionResult<VentaResponse>> PostVentas(VentaRequest request)
    {
        var error = await ValidarVenta(request);
        if (error is not null)
            return error;

        var venta = new Ventas
        {
            VehiculoId = request.VehiculoId,
            ClienteId = request.ClienteId,
            PrecioVenta = request.PrecioVenta,
            Fecha = request.Fecha ?? DateTime.UtcNow
        };

        if (!await _vtrepo.CrearVenta(venta))
            return Problem("No se pudo registrar la venta.");

        return CreatedAtAction(nameof(GetVenta), new { ventaId = venta.VentaId },
            VentaResponse.DesdeEntidad(venta));
    }

    [HttpPut("{ventaId:int}")]
    public async Task<IActionResult> PutVentas(int ventaId, VentaRequest request)
    {
        var venta = await _vtrepo.GetVenta(ventaId);
        if (venta is null)
            return NotFound();

        var error = await ValidarVenta(request, ventaId);
        if (error is not null)
            return error;

        venta.VehiculoId = request.VehiculoId;
        venta.ClienteId = request.ClienteId;
        venta.PrecioVenta = request.PrecioVenta;
        venta.Fecha = request.Fecha ?? venta.Fecha;

        if (!await _vtrepo.ActualizarVenta(venta))
            return Problem("No se pudo actualizar la venta.");

        return NoContent();
    }

    [HttpDelete("{ventaId:int}")]
    public async Task<IActionResult> DeleteVentas(int ventaId)
    {
        var venta = await _vtrepo.GetVenta(ventaId);
        if (venta is null)
            return NotFound();

        if (!await _vtrepo.BorrarVenta(venta))
            return Problem("No se pudo borrar la venta.");

        return NoContent();
    }

    private async Task<ActionResult?> ValidarVenta(VentaRequest request, int? ventaId = null)
    {
        if (request.PrecioVenta <= 0)
            return BadRequest("El precio de venta debe ser mayor que cero.");

        if (!await _vtrepo.ExisteVehiculo(request.VehiculoId))
            return NotFound("El vehiculo no existe.");

        if (!await _vtrepo.ExisteCliente(request.ClienteId))
            return NotFound("El cliente no existe.");

        if (await _vtrepo.VehiculoYaVendido(request.VehiculoId, ventaId))
            return Conflict("El vehiculo ya se vendio.");

        return null;
    }
}
