namespace AndersSantos_2026_API.Models
{
    public class Elemento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public bool Activo { get; set; }

        public Categoria Categoria { get; set; }
    }
}
