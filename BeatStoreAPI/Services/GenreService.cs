using BeatStoreAPI.DTOs;
using BeatStoreAPI.Repositories.Interfaces;
using BeatStoreAPI.Services.Interfaces;

namespace BeatStoreAPI.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public async Task<IEnumerable<GenereDTO>> GetGenresAsync()
        {
            var genres = await _genreRepository.GetAllAsync();

            return genres.Select(gen => new GenereDTO
            {
                //DTO = MODEL
                Id = gen.Id,
                Name = gen.Name
            });
        }

    }
}
