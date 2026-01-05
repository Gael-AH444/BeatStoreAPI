using BeatStoreAPI.DTOs;
using BeatStoreAPI.Models;
using BeatStoreAPI.Repositories;
using BeatStoreAPI.Repositories.Interfaces;
using BeatStoreAPI.Services.Interfaces;

namespace BeatStoreAPI.Services
{
    public class LicenseServie : ILicenseService
    {
        private readonly ILicenseRepository _licenseRepository;
        public LicenseServie(ILicenseRepository licenseRepository)
        {
            _licenseRepository = licenseRepository;
        }

        public async Task<IEnumerable<LicenseDTO>> GetLicensesAsync()
        {
            var licenses = await _licenseRepository.GetAllAsync();

            return licenses.Select(lic => new LicenseDTO
            {
                Id = lic.Id,
                Name = lic.Name,
                Description = lic.Description,
                IsExclusive = lic.IsExclusive,
            });
        }
    }
}
