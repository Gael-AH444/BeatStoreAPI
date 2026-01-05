using BeatStoreAPI.Services.Interfaces;

using Microsoft.AspNetCore.Mvc;

namespace BeatStoreAPI.Controllers
{
    [ApiController]
    [Route("api/GetGenres")]
    public class GenresController : Controller
    {
        private readonly IGenreService _genreService;

        public GenresController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var genres = await _genreService.GetGenresAsync();
            return Ok(genres);
        }
    }
}
