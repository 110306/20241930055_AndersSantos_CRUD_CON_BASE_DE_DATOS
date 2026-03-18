using AndersSantos_2026_API.Models;
using AndersSantos_2026_API.Repositories;

namespace AndersSantos_2026_API.Services
{
    public class ElementoService
    {
        private readonly IElementoRepository _repo;

        public ElementoService(IElementoRepository repo)
        {
            _repo = repo;
        }

        public List<Elemento> GetAll() => _repo.GetAll();
        public Elemento GetById(int id) => _repo.GetById(id);
        public void Add(Elemento e) => _repo.Add(e);
        public void Update(Elemento e) => _repo.Update(e);
        public void Delete(int id) => _repo.Delete(id);
    }
}
