using Microsoft.AspNetCore.Mvc;
using MyWebAPI.Models;

namespace MyWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private static List<PlayerItem> players = new()
        {
            new PlayerItem() { Id = 1, Name = "Player 1"},
            new PlayerItem() { Id = 2, Name = "Player 2"},
            new PlayerItem() { Id = 3, Name = "Player 3"},
            new PlayerItem() { Id = 4, Name = "Player 4"},
            new PlayerItem() { Id = 5, Name = "Player 5"},
        };
        
        // ======================================================
        // 🔹 GET /api/player
        // Отримати всі завдання
        // ======================================================
        [HttpGet]
        public ActionResult<IEnumerable<PlayerItem>> GetAll()
        {
            // Ok(...) → повертає HTTP 200 + JSON-дані
            return Ok(players);
        }
        
        // ======================================================
        // 🔹 GET /api/player/{id}
        // Отримати конкретне завдання за його ID
        // ======================================================
        [HttpGet("{id}")]
        public ActionResult<PlayerItem> GetById(int id)
        {
            // Пошук елемента у списку
            var player = players.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404 Not Found
            if (player == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Якщо знайдено → повертаємо 200 OK з об’єктом
            return Ok(player);
        }
        
        // ======================================================
        // 🔹 POST /api/player
        // Додати нове завдання
        // ======================================================
        [HttpPost]
        public ActionResult<PlayerItem> Create(PlayerItem newPlayer)
        {
            // Присвоюємо новий ID (останній + 1)
            newPlayer.Id = players.Count + 1;

            // Додаємо елемент у список
            players.Add(newPlayer);

            // CreatedAtAction → повертає 201 Created + лінк на новий ресурс
            return CreatedAtAction(nameof(GetById), new { id = newPlayer.Id }, newPlayer);
        }
        
        // ======================================================
        // 🔹 PUT /api/player/{id}
        // Оновити існуюче завдання
        // ======================================================
        [HttpPut("{id}")]
        public IActionResult Update(int id, PlayerItem updatedPlayer)
        {
            // Знаходимо елемент у списку
            var player = players.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404 Not Found
            if (player == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Оновлюємо поля
            player.Name = updatedPlayer.Name;

            // NoContent → HTTP 204 (успішно, але без тіла відповіді)
            return NoContent();
        }
        
        // ======================================================
        // 🔹 DELETE /api/player/{id}
        // Видалити завдання
        // ======================================================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // Знаходимо елемент
            var player = players.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404
            if (player == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Видаляємо зі списку
            players.Remove(player);

            // Повертаємо 204 No Content
            return NoContent();
        }
    }
} 