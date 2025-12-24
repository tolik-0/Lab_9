using Microsoft.AspNetCore.Mvc;
using pizza_api.Models;
using pizza_api.Repositories;

namespace pizza_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PizzasController : ControllerBase
    {
        private readonly PizzaRepository _repo;
        public PizzasController(PizzaRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_repo.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var pizza = _repo.Get(id);
            return pizza is null ? NotFound() : Ok(pizza);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Pizza pizza)
        {
            var created = _repo.Add(pizza);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Pizza pizza)
        {
            return _repo.Update(id, pizza) ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return _repo.Delete(id) ? NoContent() : NotFound();
        }
    }
}
