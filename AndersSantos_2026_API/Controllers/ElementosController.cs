using AndersSantos_2026_API.Models;
using AndersSantos_2026_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AndersSantos_2026_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ElementosController : ControllerBase
    {
        private readonly ElementoService _service;

        public ElementosController(ElementoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var e = _service.GetById(id);
            if (e == null) return NotFound();
            return Ok(e);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Elemento e)
        {
            _service.Add(e);
            return Ok();
        }

        [HttpPut]
        public IActionResult Put([FromBody] Elemento e)
        {
            _service.Update(e);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
    }
}