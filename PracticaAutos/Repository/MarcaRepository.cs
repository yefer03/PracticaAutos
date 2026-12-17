using Microsoft.EntityFrameworkCore;
using PracticaAutos.Data;
using PracticaAutos.Models;
using PracticaAutos.Repository.IRepository;

namespace PracticaAutos.Repository
{
    public class MarcaRepository : IMarcaRepository
    {
        private readonly ApplicationDbContext _context;

        public MarcaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ActualizarMarca(Marcas marca)
        {
            _context.Marcas.Update(marca);
            return await Guardar();
        }

        public Task<bool> BorrarMarca(Marcas marca)
        {
            _context.Marcas.Remove(marca);
            return Guardar();
        }

        public async Task<bool> CrearMarca(Marcas marca)
        {
            _context.Marcas.Add(marca);
            return await Guardar();
        }

        public async Task<Marcas?> GetMarca(int marcaId) =>
            await _context.Marcas.FindAsync(marcaId);

        public async Task<IEnumerable<Marcas>> GetMarcas()=>
            await _context.Marcas.AsNoTracking().OrderBy(v => v.MarcaId).ToListAsync();

        public Task<bool> ExisteMarca(int marcaId) =>
            _context.Marcas.AnyAsync(c => c.MarcaId == marcaId);

        private async Task<bool> Guardar() => await _context.SaveChangesAsync() > 0;
    }
}
