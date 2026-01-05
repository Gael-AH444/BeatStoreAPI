using BeatStoreAPI.DTOs;

namespace BeatStoreAPI.Services.Interfaces
{
    public interface IGenreService
    {
        Task<IEnumerable<GenereDTO>> GetGenresAsync();
    }
}
