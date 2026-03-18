using AndersSantos_2026_API.Models;

namespace AndersSantos_2026_API.Repositories
{
    public interface IElementoRepository
    {
        List<Elemento> GetAll();
        Elemento GetById(int id);
        void Add(Elemento elemento);
        void Update(Elemento elemento);
        void Delete(int id);
    }
}