using MyWebAPIMongoDB.Models;
using MyWebAPIMongoDB.Repositories.Interfaces;
using MyWebAPIMongoDB.Services.Interfaces;


namespace MyWebAPIMongoDB.Services.Implementation
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _repo;

        public PlayerService(IPlayerRepository repo) => _repo = repo;

        public async Task<IEnumerable<PlayerItem>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<PlayerItem?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task<PlayerItem> CreateAsync(PlayerItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
                throw new ArgumentException("Ім'я гравця обов'язкове.");
            if (item.Name.Length < 2)
                throw new ArgumentException("Ім'я має містити мінімум 2 символи.");

            return await _repo.CreateAsync(item);
        }

        public async Task<bool> UpdateAsync(int id, PlayerItem item)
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