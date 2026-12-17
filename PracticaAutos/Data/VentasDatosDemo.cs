using PracticaAutos.Models;

namespace PracticaAutos.Data;

public static class VentasDatosDemo
{
    public static async Task Cargar(ApplicationDbContext context)
    {
        context.Marcas.Add(new Marcas { MarcaId = 1, Nombre = "Renault" });
        context.Clientes.AddRange(
            new Clientes { ClienteId = 1, Nombre = "Ana", Ciudad = "Medellin" },
            new Clientes { ClienteId = 2, Nombre = "Luis", Ciudad = "Bello" });
        context.Vehiculos.AddRange(
            new Vehiculos { VehiculoId = 1, Modelo = "Logan", Anio = "2023", PrecioLista = 52_000_000, MarcaId = 1 },
            new Vehiculos { VehiculoId = 2, Modelo = "Duster", Anio = "2024", PrecioLista = 82_000_000, MarcaId = 1 });
        await context.SaveChangesAsync();
    }
}
