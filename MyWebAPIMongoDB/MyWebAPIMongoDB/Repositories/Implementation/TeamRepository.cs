using MyWebAPIMongoDB.Models;
using MyWebAPIMongoDB.Repositories.Interfaces;


namespace MyWebAPIMongoDB.Repositories.Implementation
{
    public class TeamRepository : ITeamRepository
    {
        private static readonly List<TeamItem> _data = new()
        {
            new TeamItem() { Id = 1, Name = "Team 1", MaxPlayers = 5 },
            new TeamItem() { Id = 2, Name = "Team 2", MaxPlayers = 5 },
            new TeamItem() { Id = 3, Name = "Team 3", MaxPlayers = 10 },
        };

        public Task<IEnumerable<TeamItem>> GetAllAsync() => Task.FromResult(_data.AsEnumerable());

        public Task<TeamItem?> GetByIdAsync(int id) =>
            Task.FromResult(_data.FirstOrDefault(x => x.Id == id));

        public Task<TeamItem> CreateAsync(TeamItem entity)
        {
            entity.Id = _data.Max(x => x.Id) + 1;
            _data.Add(entity);
            return Task.FromResult(entity);
        }

        public Task UpdateAsync(TeamItem entity)
        {
            var existing = _data.FirstOrDefault(x => x.Id == entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.MaxPlayers = entity.MaxPlayers;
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