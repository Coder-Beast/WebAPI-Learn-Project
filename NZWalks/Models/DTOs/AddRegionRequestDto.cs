using System.ComponentModel.DataAnnotations;

namespace NZWalks.Models.DTOs
{
    public class AddRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Code Has to be a minimum of 3 Characters")]
        [MaxLength(3, ErrorMessage = "Code Has to be a Maximum of 3 Characters")]
        public string Code { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "Name Has to be a Maximum of 100 Characters")]

        public string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
