using BeatStoreAPI.DTOs;
using BeatStoreAPI.Models;

namespace BeatStoreAPI.Services.Interfaces
{
    public interface IBeatService
    {
        Task<IEnumerable<BeatDTO>> GetBeatsAsync();
        Task<BeatDetailDTO?> GetByIdAsync(int beatId);
    }
}
