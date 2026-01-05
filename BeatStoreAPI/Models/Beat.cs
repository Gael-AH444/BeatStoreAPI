using System.ComponentModel.DataAnnotations;

namespace BeatStoreAPI.Models
{
    public class Beat
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int GenreID { get; set; }
        public int Bpm { get; set; }
        public string Scale { get; set; }
        public string PreviewUrl { get; set; }
        public bool IsSoldExclusive { get; set; }
    }
}
