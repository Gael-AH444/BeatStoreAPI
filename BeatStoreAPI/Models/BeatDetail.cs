namespace BeatStoreAPI.Models
{
    public class BeatDetail
    {
        // Beat
        public int BeatId { get; set; }
        public string Title { get; set; }
        public int Bpm { get; set; }
        public string Scale { get; set; }
        public string PreviewUrl { get; set; }
        public bool IsSoldExclusive { get; set; }

        // Genre
        public int GenreId { get; set; }
        public string GenreName { get; set; }

        // License (1 fila = 1 licencia)
        public int LicenseId { get; set; }
        public string LicenseName { get; set; }
        public decimal Price { get; set; }
    }
}
