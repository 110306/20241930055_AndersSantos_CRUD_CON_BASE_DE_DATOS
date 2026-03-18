using AndersSantos_2026_API.Models;

namespace AndersSantos_2026_API.Repositories
{
    public interface ICategoriaRepository
    {
        List<Categoria> GetAll();
        void Add(Categoria categoria);
    }
}