using BeatStoreAPI.DTOs;

namespace BeatStoreAPI.Services.Interfaces
{
    public interface ILicenseService
    {
        Task<IEnumerable<LicenseDTO>> GetLicensesAsync();
    }
}
