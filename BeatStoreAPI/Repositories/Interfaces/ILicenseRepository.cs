using BeatStoreAPI.Models;

namespace BeatStoreAPI.Repositories.Interfaces
{
    public interface ILicenseRepository
    {
        Task<IEnumerable<License>> GetAllAsync();
    }
}
