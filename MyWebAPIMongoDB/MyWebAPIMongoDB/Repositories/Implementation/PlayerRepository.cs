using MyWebAPIMongoDB.Models;
using MyWebAPIMongoDB.Repositories.Interfaces;

namespace MyWebAPIMongoDB.Repositories.Implementation
{
    public class PlayerRepository : IPlayerRepository
    {
        private static readonly List<PlayerItem> _data = new()
        {
            new PlayerItem() { Id = 1, Name = "Player 1"},
            new PlayerItem() { Id = 2, Name = "Player 2"},
            new PlayerItem() { Id = 3, Name = "Player 3"},
            new PlayerItem() { Id = 4, Name = "Player 4"},
            new PlayerItem() { Id = 5, Name = "Player 5"},
        };
        
        public Task<IEnumerable<PlayerItem>> GetAllAsync() => Task.FromResult(_data.AsEnumerable());
        
        public Task<PlayerItem?> GetByIdAsync(int id) => 
            Task.FromResult(_data.FirstOrDefault(x => x.Id == id));

        public Task<PlayerItem> CreateAsync(PlayerItem entity)
        {
            entity.Id = _data.Max(x => x.Id) + 1;
            _data.Add(entity);
            return Task.FromResult(entity);
        }

        public Task UpdateAsync(PlayerItem entity)
        {
            var existing = _data.FirstOrDefault(x => x.Id == entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var item = _data.FirstOrDefault(x => x.Id == id);
            if (item != null) _data.Remove(item);
            return Task.CompletedTask;
        }
    }
}