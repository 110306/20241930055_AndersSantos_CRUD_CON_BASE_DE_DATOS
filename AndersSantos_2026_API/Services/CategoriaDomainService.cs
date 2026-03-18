using AndersSantos_2026_API.Models;

namespace AndersSantos_2026_API.Services
{
    public class CategoriaDomainService
    {
        public bool EsValida(Categoria c)
        {
            return !string.IsNullOrEmpty(c.Nombre);
        }
    }
}

