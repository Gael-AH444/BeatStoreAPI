using System.ComponentModel.DataAnnotations;

namespace BeatStoreAPI.DTOs
{
    public class LicenseDTO
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        [Required]
        public bool IsExclusive { get; set; }
    }
}
