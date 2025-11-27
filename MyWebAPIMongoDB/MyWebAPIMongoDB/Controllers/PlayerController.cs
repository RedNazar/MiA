using Microsoft.AspNetCore.Mvc;
using MyWebAPIMongoDB.Models;
using MyWebAPIMongoDB.Services.Interfaces;

namespace MyWebAPIMongoDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _service;

        public PlayerController(IPlayerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlayerItem>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<PlayerItem>> GetById(int id)
        {
            var player = await _service.GetByIdAsync(id);
            return player == null ? NotFound() : Ok(player);
        }

        [HttpPost]
        public async Task<ActionResult<PlayerItem>> Create(PlayerItem item)
        {
            try
            {
                var created = await _service.CreateAsync(item);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PlayerItem item)
            => await _service.UpdateAsync(id, item) ? NoContent() : NotFound();

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
            => await _service.DeleteAsync(id) ? NoContent() : NotFound();
    }
}