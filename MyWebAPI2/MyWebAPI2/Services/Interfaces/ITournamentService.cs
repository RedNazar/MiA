using MyWebAPI2.Models;
using Microsoft.AspNetCore.Mvc;

namespace MyWebAPI2.Services.Interfaces
{
    public interface ITournamentService
    {
        Task<IEnumerable<TournamentItem>> GetAllAsync();
        Task<TournamentItem?> GetByIdAsync(int id);
        Task<TournamentItem> CreateAsync(TournamentItem item);
        Task<bool> UpdateAsync(int id, TournamentItem item);
        Task<bool> DeleteAsync(int id);
    }
}