using MyWebAPIMongoDB.Models;
using MyWebAPIMongoDB.Repositories.Interfaces;
using MyWebAPIMongoDB.Services.Interfaces;

namespace MyWebAPIMongoDB.Services.Implementation
{
    public class TournamentService : ITournamentService
    {
        private readonly ITournamentRepository _repo;

        public TournamentService(ITournamentRepository repo) => _repo = repo;

        public Task<IEnumerable<TournamentItem>> GetAllAsync() => _repo.GetAllAsync();

        public Task<TournamentItem?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public async Task<TournamentItem> CreateAsync(TournamentItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
                throw new ArgumentException("Назва турніру обов'язкова");
            if (item.MaxTeams < 2 || item.MaxTeams > 128)
                throw new ArgumentException("Кількість команд має бути від 2 до 128");

            return await _repo.CreateAsync(item);
        }

        public async Task<bool> UpdateAsync(int id, TournamentItem item)
        {
            var exists = await _repo.GetByIdAsync(id);
            if (exists == null) return false;

            item.Id = id;
            await _repo.UpdateAsync(item);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var exists = await _repo.GetByIdAsync(id);
            if (exists == null) return false;

            await _repo.DeleteAsync(id);
            return true;
        }
    }
}