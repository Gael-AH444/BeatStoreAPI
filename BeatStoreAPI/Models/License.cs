namespace BeatStoreAPI.Models
{
    public class License
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsExclusive { get; set; }
    }
}
