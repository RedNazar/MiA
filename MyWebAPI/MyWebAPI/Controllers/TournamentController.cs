using Microsoft.AspNetCore.Mvc;
using MyWebAPI.Models;

namespace MyWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TournamentController : ControllerBase
    {
        private static List<TournamentItem> tournaments = new()
        {
            new TournamentItem { Id = 1, Name = "Tournament 1", MaxTeams = 6, Format = "5x5" },
            new TournamentItem { Id = 2, Name = "Tournament 2", MaxTeams = 4, Format = "3x3" },
        };

        // ======================================================
        // 🔹 GET /api/tournament
        // Отримати всі завдання
        // ======================================================
        [HttpGet]
        public ActionResult<IEnumerable<TournamentItem>> GetAll()
        {
            // Ok(...) → повертає HTTP 200 + JSON-дані
            return Ok(tournaments);
        }

        // ======================================================
        // 🔹 GET /api/tournament/{id}
        // Отримати конкретне завдання за його ID
        // ======================================================
        [HttpGet("{id}")]
        public ActionResult<TournamentItem> GetById(int id)
        {
            // Пошук елемента у списку
            var tournament = tournaments.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404 Not Found
            if (tournament == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Якщо знайдено → повертаємо 200 OK з об’єктом
            return Ok(tournament);
        }

        // ======================================================
        // 🔹 POST /api/tournament
        // Додати нове завдання
        // ======================================================
        [HttpPost]
        public ActionResult<TournamentItem> Create(TournamentItem newTournament)
        {
            // Перевірка: назва не повинна бути порожньою
            if (string.IsNullOrWhiteSpace(newTournament.Name))
                return BadRequest("Поле 'Name' не може бути порожнім.");

            // Присвоюємо новий ID (останній + 1)
            newTournament.Id = tournaments.Count + 1;

            // Додаємо елемент у список
            tournaments.Add(newTournament);

            // CreatedAtAction → повертає 201 Created + лінк на новий ресурс
            return CreatedAtAction(nameof(GetById), new { id = newTournament.Id }, newTournament);
        }
        
        // ======================================================
        // 🔹 PUT /api/tournament/{id}
        // Оновити існуюче завдання
        // ======================================================
        [HttpPut("{id}")]
        public IActionResult Update(int id, TournamentItem updatedTournament)
        {
            // Знаходимо елемент у списку
            var tournament = tournaments.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404 Not Found
            if (tournament == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Оновлюємо поля
            tournament.Name = updatedTournament.Name;
            tournament.MaxTeams = updatedTournament.MaxTeams;
            tournament.Format = updatedTournament.Format;

            // NoContent → HTTP 204 (успішно, але без тіла відповіді)
            return NoContent();
        }
                    
        // ======================================================
        // 🔹 DELETE /api/tournament/{id}
        // Видалити завдання
        // ======================================================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // Знаходимо елемент
            var tournament = tournaments.FirstOrDefault(t => t.Id == id);

            // Якщо не знайдено → 404
            if (tournament == null)
                return NotFound($"Завдання з ID={id} не знайдено.");

            // Видаляємо зі списку
            tournaments.Remove(tournament);

            // Повертаємо 204 No Content
            return NoContent();
        }
    }
}