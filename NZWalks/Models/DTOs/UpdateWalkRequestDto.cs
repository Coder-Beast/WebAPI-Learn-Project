using System.ComponentModel.DataAnnotations;

namespace NZWalks.Models.DTOs
{
    public class UpdateWalkRequestDto
    {
        [Required]
        [MaxLength(100, ErrorMessage = "Name Has to be a Maximum of 100 Characters")]
        public string Name { get; set; }
        [Required]
        [Range(0, 60)]
        public double LengthInKm { get; set; }
        [Required]
        [MaxLength(1000, ErrorMessage = "Name Has to be a Maximum of 1000 Characters")]
        public string description { get; set; }
        public string? WalkImageUrl { get; set; }
        [Required]
        public Guid DifficultyId { get; set; }
        [Required]
        public Guid RegionId { get; set; }
    }
}
