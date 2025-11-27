using MyWebAPIMongoDB.Models;
using MyWebAPIMongoDB.Repositories.Interfaces;
using MyWebAPIMongoDB.Services.Interfaces;

namespace MyWebAPIMongoDB.Services.Implementation
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository _repo;

        public TeamService(ITeamRepository repo) => _repo = repo;

        public async Task<IEnumerable<TeamItem>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<TeamItem?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task<TeamItem> CreateAsync(TeamItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
                throw new ArgumentException("Назва команди обов'язкова.");
            if (item.MaxPlayers < 1 || item.MaxPlayers > 50)
                throw new ArgumentException("MaxPlayers має бути від 1 до 50.");

            return await _repo.CreateAsync(item);
        }

        public async Task<bool> UpdateAsync(int id, TeamItem item)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            item.Id = id;
            await _repo.UpdateAsync(item);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            await _repo.DeleteAsync(id);
            return true;
        }
    }
}