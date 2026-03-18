using AndersSantos_2026_API.Models;
using AndersSantos_2026_API.Repositories;

namespace AndersSantos_2026_API.Services
{
    public class CategoriaService
    {
        private readonly ICategoriaRepository _repo;
        private readonly CategoriaDomainService _domain;

        public CategoriaService(ICategoriaRepository repo, CategoriaDomainService domain)
        {
            _repo = repo;
            _domain = domain;
        }

        public List<Categoria> GetAll()
        {
            return _repo.GetAll();
        }

        public bool Add(Categoria c)
        {
            if (!_domain.EsValida(c))
                return false;

            _repo.Add(c);
            return true;
        }
    }
}
