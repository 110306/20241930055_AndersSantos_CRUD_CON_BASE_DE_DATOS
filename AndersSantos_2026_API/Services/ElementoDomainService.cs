using AndersSantos_2026_API.Models;

namespace AndersSantos_2026_API.Services
{
    public class ElementoDomainService
    {
        public bool EsValido(Elemento e)
        {
            return !string.IsNullOrEmpty(e.Nombre);
        }
    }
}