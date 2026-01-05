using System.ComponentModel.DataAnnotations;

namespace BeatStoreAPI.DTOs
{
    public class GenereDTO
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    }
}
