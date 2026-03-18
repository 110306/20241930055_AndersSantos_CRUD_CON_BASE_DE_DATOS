using AndersSantos_2026_API.Models;
using AndersSantos_2026_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AndersSantos_2026_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaService _service;

        public CategoriasController(CategoriaService service)
        {
            _service = service;
        }

        // GET: api/categorias
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        // POST: api/categorias
        [HttpPost]
        public IActionResult Post([FromBody] Categoria c)
        {
            var result = _service.Add(c);

            if (!result)
                return BadRequest("Nombre inválido");

            return Ok();
        }
    }
}