using BeatStoreAPI.Models;

namespace BeatStoreAPI.Repositories.Interfaces
{
    public interface IBeatRepository
    {
        Task<IEnumerable<Beat>> GetAllAsync();
        Task<IEnumerable<BeatDetail?>> GetByIdAsync(int beatId);
    }
}
