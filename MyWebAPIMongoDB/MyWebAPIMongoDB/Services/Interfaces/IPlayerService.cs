using MyWebAPIMongoDB.Models;
using Microsoft.AspNetCore.Mvc;

namespace MyWebAPIMongoDB.Services.Interfaces
{
    public interface IPlayerService
    {
        Task<IEnumerable<PlayerItem>> GetAllAsync();
        Task<PlayerItem?> GetByIdAsync(int id);
        Task<PlayerItem> CreateAsync(PlayerItem item);
        Task<bool> UpdateAsync(int id, PlayerItem item);
        Task<bool> DeleteAsync(int id);
    }
}