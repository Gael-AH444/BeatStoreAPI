namespace BeatStoreAPI.Models
{
    public class Dowload
    {
        public int Id { get; set; }
        public string FileType { get; set; }
        public string FileUrl { get; set; }
        public DateTime DownloadedAt { get; set; }
    }
}
