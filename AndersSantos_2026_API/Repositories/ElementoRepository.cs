using AndersSantos_2026_API.Data;
using AndersSantos_2026_API.Models;

namespace AndersSantos_2026_API.Repositories
{
    public class ElementoRepository : IElementoRepository
    {
        private readonly AppDbContext _context;

        public ElementoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Elemento> GetAll() => _context.Elementos.ToList();

        public Elemento GetById(int id) => _context.Elementos.Find(id);

        public void Add(Elemento elemento)
        {
            _context.Elementos.Add(elemento);
            _context.SaveChanges();
        }

        public void Update(Elemento elemento)
        {
            _context.Elementos.Update(elemento);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var e = _context.Elementos.Find(id);
            if (e != null)
            {
                _context.Elementos.Remove(e);
                _context.SaveChanges();
            }
        }
    }
}                                                                                                                                       
