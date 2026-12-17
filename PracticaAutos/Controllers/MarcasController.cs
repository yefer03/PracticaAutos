using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticaAutos.Data;
using PracticaAutos.Models;
using PracticaAutos.Models.DTOs;
using PracticaAutos.Repository.IRepository;

[Route("api/[controller]")]
[ApiController]
public class MarcasController : ControllerBase
{

    private readonly IMarcaRepository _marcarepo;

    public MarcasController(IMarcaRepository marcarepo)
    {
        _marcarepo = marcarepo;
    }


    // GET: api/Marcas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Marcas>>> GetMarcas()
    {
        var marcas = await _marcarepo.GetMarcas();
        return Ok(marcas);
    }

    // GET: api/Marcas/5
    [HttpGet("{marcaid}")]
    public async Task<ActionResult<Marcas>> GetMarcas(int marcaid)
    {
        var marcas = await _marcarepo.GetMarca(marcaid);

        if (marcas == null)
            return NotFound();

        return marcas;
    }

    // PUT: api/Marcas/5
    [HttpPut("{marcaid}")]
    public async Task<IActionResult> PutMarcas(int marcaid, Marcas request)
    {
        var marca = await _marcarepo.GetMarca(marcaid);
        if (marca is null)
            return NotFound();

        if (!await _marcarepo.ActualizarMarca(marca))
            return Problem("No se pudo actualizar la marca.");

        return NoContent();
    }

    // POST: api/Marcas
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Marcas>> PostMarcas(Marcas request)
    {
        if (!await _marcarepo.CrearMarca(request))
            return Problem("No se pudo registrar la marca.");

        return Ok("Marca registrada correctamente.");
    }

    // DELETE: api/Marcas/5
    [HttpDelete("{marcaid}")]
    public async Task<IActionResult> DeleteMarcas(int marcaid)
    {
        var marca = await _marcarepo.GetMarca(marcaid);
        if (marca is null)
            return NotFound();

        if (!await _marcarepo.BorrarMarca(marca))
            return Problem("No se pudo borrar la marca.");

        return NoContent();
    }


}
