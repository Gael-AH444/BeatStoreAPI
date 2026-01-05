using BeatStoreAPI.Services.Interfaces;

using Microsoft.AspNetCore.Mvc;

namespace BeatStoreAPI.Controllers
{
    [ApiController]
    [Route("api/beats")]
    public class BeatsController : Controller
    {
        private readonly IBeatService _service;

        public BeatsController(IBeatService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var beats = await _service.GetBeatsAsync();
            return Ok(beats);
        }

        [HttpGet("{beatId:int}")]
        public async Task<IActionResult> GetBeatById(int beatId)
        {
            var beat = await _service.GetByIdAsync(beatId);

            if (beat == null)
                return NotFound();

            return Ok(beat);
        }
    }
}
