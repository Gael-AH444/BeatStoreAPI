using BeatStoreAPI.Services.Interfaces;

using Microsoft.AspNetCore.Mvc;

namespace BeatStoreAPI.Controllers
{
    [ApiController]
    [Route("api/GetLicenses")]
    public class LicensesController : Controller
    {
        private readonly ILicenseService _licenseService;
        public LicensesController(ILicenseService licenseService)
        {
            _licenseService = licenseService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var licenses = await _licenseService.GetLicensesAsync();
            return Ok(licenses);
        }
    }
}
