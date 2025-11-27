using Microsoft.AspNetCore.Mvc;
using MyWebAPI.Models;

namespace MyWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamController : ControllerBase
    {
        private static List<TeamItem> teams = new()
        {
            new TeamItem() { Id = 1, Name = "Team 1", MaxPlayers = 5},
            new TeamItem() { Id = 2, Name = "Team 2", MaxPlayers = 5},
            new TeamItem() { Id = 3, Name = "Team 3", MaxPlayers = 10},
        };
        
        // ======================================================
        // 🔹 GET /api/team
        // Отримати всі завдання
        // ======================================================
        [HttpGet]
        public ActionResult<IEnumerable<TeamItem>> GetAll()
        {
            // Ok(...) → повертає HTTP 200 + JSON-дані
            return Ok(teams);
        }
        
        // ======================================================
        // 🔹 GET /api/team/{id}
        // Отримати конкретне завдання за його ID
        // ======================================================
        [HttpGet("{id}")]
        public ActionResult<TeamItem> GetById(int id)
        {
            // Пошук елемента у списку
            var team = teams.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404 Not Found
            if (team == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Якщо знайдено → повертаємо 200 OK з об’єктом
            return Ok(team);
        }
        
        // ======================================================
        // 🔹 POST /api/team
        // Додати нове завдання
        // ======================================================
        [HttpPost]
        public ActionResult<TeamItem> Create(TeamItem newTeam)
        {
            // Перевірка: назва не повинна бути порожньою
            if (string.IsNullOrWhiteSpace(newTeam.Name))
                return BadRequest("Поле 'Name' не може бути порожнім.");

            // Присвоюємо новий ID (останній + 1)
            newTeam.Id = teams.Count + 1;

            // Додаємо елемент у список
            teams.Add(newTeam);

            // CreatedAtAction → повертає 201 Created + лінк на новий ресурс
            return CreatedAtAction(nameof(GetById), new { id = newTeam.Id }, newTeam);
        }
        
        // ======================================================
        // 🔹 PUT /api/team/{id}
        // Оновити існуюче завдання
        // ======================================================
        [HttpPut("{id}")]
        public IActionResult Update(int id, TeamItem updatedTeam)
        {
            // Знаходимо елемент у списку
            var team = teams.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404 Not Found
            if (team == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Оновлюємо поля
            team.Name = updatedTeam.Name;
            team.MaxPlayers = updatedTeam.MaxPlayers;

            // NoContent → HTTP 204 (успішно, але без тіла відповіді)
            return NoContent();
        }
        
        // ======================================================
        // 🔹 DELETE /api/team/{id}
        // Видалити завдання
        // ======================================================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // Знаходимо елемент
            var team = teams.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404
            if (team == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Видаляємо зі списку
            teams.Remove(team);

            // Повертаємо 204 No Content
            return NoContent();
        }
    }
}