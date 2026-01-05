using System.ComponentModel.DataAnnotations;

namespace BeatStoreAPI.DTOs
{
    public class BeatDTO
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public int GenreID { get; set; }
        public int Bpm { get; set; }
        public string Scale { get; set; }
        public string PreviewUrl { get; set; }
        [Required]
        public bool IsSoldExclusive { get; set; }
    }
}
