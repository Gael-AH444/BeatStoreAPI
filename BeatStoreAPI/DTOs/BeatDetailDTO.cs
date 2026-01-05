using System.ComponentModel.DataAnnotations;

namespace BeatStoreAPI.DTOs
{
    public class BeatDetailDTO
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public int Bpm { get; set; }
        public string Scale { get; set; }
        public string PreviewUrl { get; set; }
        public bool IsSoldExclusive { get; set; }
        public string Genre { get; set; }

        public List<BeatLicenseDTO> Licenses { get; set; }
    }
}
