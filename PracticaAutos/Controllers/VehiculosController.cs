using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticaAutos.Data;
using PracticaAutos.Models;
using PracticaAutos.Repository.IRepository;

[Route("api/[controller]")]
[ApiController]
public class VehiculosController : ControllerBase
{
    private readonly IVehiculoRepository _context;
    public VehiculosController(IVehiculoRepository context)
    {
        _context = context;
    }

    // GET: api/Vehiculos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Vehiculos>>> GetVehiculos()
    {
        var vehiculos = await _context.GetVehiculos();
        return Ok(vehiculos);
    }

    // GET: api/Vehiculos/5
    [HttpGet("{vehiculoid}")]
    public async Task<ActionResult<Vehiculos>> GetVehiculos(int vehiculoid)
    {
        var vehiculos = await _context.GetVehiculo(vehiculoid);

        if (vehiculos == null)
        {
            return NotFound();
        }

        return vehiculos;
    }

    // PUT: api/Vehiculos/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{vehiculoid}")]
    public async Task<IActionResult> PutVehiculos(int vehiculoid, Vehiculos vehiculos)
    {
        if (vehiculoid != vehiculos.VehiculoId)
            return BadRequest();

        if (!await _context.ExisteVehiculo(vehiculoid))
            return NotFound("Vehículo no encontrado");

        try
        {
            await _context.ActualizarVehiculo(vehiculos);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ExisteVehiculo(vehiculoid))
                return NotFound();
            else
                throw;
        }

        return Ok(new { vehiculos, message = "Vehículo actualizado correctamente" });
    }

    // POST: api/Vehiculos
    [HttpPost]
    public async Task<ActionResult<Vehiculos>> PostVehiculos(Vehiculos vehiculos)
    {
        if (!await _context.CrearVehiculo(vehiculos))
            return Problem("No se pudo registrar el vehículo.");

        return Ok("Vehículo registrado correctamente.");
    }

    // DELETE: api/Vehiculos/5
    [HttpDelete("{vehiculoid}")]
    public async Task<IActionResult> DeleteVehiculos(int vehiculoid)
    {
        if (!await _context.ExisteVehiculo(vehiculoid))
            return NotFound("Vehículo no encontrado");

        await _context.BorrarVehiculo(vehiculoid);

        return NoContent();
    }

}
