namespace BeatStoreAPI.Models
{
    public class BeatLicense
    {
        public int Id { get; set; }
        public int BeatID { get; set; }
        public int LicenseID { get; set; }
        public decimal Price { get; set; }
    }
}
