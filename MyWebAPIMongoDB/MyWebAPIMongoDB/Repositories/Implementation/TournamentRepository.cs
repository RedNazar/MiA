using MyWebAPIMongoDB.Models;
using MyWebAPIMongoDB.Repositories.Interfaces;

namespace MyWebAPIMongoDB.Repositories.Implementation
{
    public class TournamentRepository : ITournamentRepository
    {
        private static readonly List<TournamentItem> _data = new()
        {
            new() { Id = 1, Name = "Summer Cup 2025", MaxTeams = 8, Format = "5x5" },
            new() { Id = 2, Name = "Winter League", MaxTeams = 16, Format = "3x3" }
        };
        
        public Task<IEnumerable<TournamentItem>> GetAllAsync() => Task.FromResult(_data.AsEnumerable());
        
        public Task<TournamentItem?> GetByIdAsync(int id) => 
            Task.FromResult(_data.FirstOrDefault(x => x.Id == id));

        public Task<TournamentItem> CreateAsync(TournamentItem entity)
        {
            entity.Id = _data.Max(x => x.Id) + 1;
            _data.Add(entity);
            return Task.FromResult(entity);
        }

        public Task UpdateAsync(TournamentItem entity)
        {
            var existing = _data.FirstOrDefault(x => x.Id == entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.MaxTeams = entity.MaxTeams;
                existing.Format = entity.Format;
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