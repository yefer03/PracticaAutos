using PracticaAutos.Models;

namespace PracticaAutos.Repository.IRepository
{
    public interface IMarcaRepository
    {
        Task<bool> CrearMarca(Marcas marca);
        Task<Marcas?> GetMarca(int marcaId);
        Task<IEnumerable<Marcas>> GetMarcas();
        Task<bool> ActualizarMarca(Marcas marca);
        Task<bool> BorrarMarca(Marcas marca);
        Task<bool> ExisteMarca(int marcaId);
    }
}
