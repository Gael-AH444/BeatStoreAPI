using BeatStoreAPI.DTOs;
using BeatStoreAPI.Models;
using BeatStoreAPI.Repositories.Interfaces;
using BeatStoreAPI.Services.Interfaces;

namespace BeatStoreAPI.Services
{
    public class BeatService : IBeatService
    {
        private readonly IBeatRepository _beatsRepository;

        public BeatService(IBeatRepository beatsRepository)
        {
            _beatsRepository = beatsRepository;
        }

        public async Task<IEnumerable<BeatDTO>> GetBeatsAsync()
        {
            var beats = await _beatsRepository.GetAllAsync();

            return beats.Select(b => new BeatDTO
            {
                Id = b.Id,
                Title = b.Title,
                GenreID = b.GenreID,
                Bpm = b.Bpm,
                Scale = b.Scale,
                PreviewUrl = b.PreviewUrl,
                IsSoldExclusive = b.IsSoldExclusive
            });
        }

        public async Task<BeatDetailDTO?> GetByIdAsync(int beatId)
        {
            //Retorna todas las filas relacionadas con el beatId proporcionado (IEnummerable<BeatDetail>)
            var beatRows = (await _beatsRepository.GetByIdAsync(beatId)).ToList();

            if (!beatRows.Any())
                return null;

            var first = beatRows.First();

            return new BeatDetailDTO
            {
                Id = first.BeatId,
                Title = first.Title,
                Bpm = first.Bpm,
                Scale = first.Scale,
                PreviewUrl = first.PreviewUrl,
                IsSoldExclusive = first.IsSoldExclusive,
                Genre = first.GenreName,

                Licenses = beatRows.Select(r => new BeatLicenseDTO
                {
                    LicenseId = r.LicenseId,
                    LicenseName = r.LicenseName,
                    Price = r.Price
                }).ToList()
            };
        }
    }
}
