using AndersSantos_2026_API.Data;
using AndersSantos_2026_API.Models;

namespace AndersSantos_2026_API.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Categoria> GetAll()
        {
            return _context.Categorias.ToList();
        }

        public void Add(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            _context.SaveChanges();
        }
    }
}
