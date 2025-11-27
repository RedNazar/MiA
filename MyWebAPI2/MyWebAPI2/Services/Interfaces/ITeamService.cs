using MyWebAPI2.Models;
using Microsoft.AspNetCore.Mvc;

namespace MyWebAPI2.Services.Interfaces
{
    public interface ITeamService
    {
        Task<IEnumerable<TeamItem>> GetAllAsync();
        Task<TeamItem?> GetByIdAsync(int id);
        Task<TeamItem> CreateAsync(TeamItem item);
        Task<bool> UpdateAsync(int id, TeamItem item);
        Task<bool> DeleteAsync(int id);
    }
}