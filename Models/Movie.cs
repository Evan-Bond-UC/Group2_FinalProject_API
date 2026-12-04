using System.ComponentModel.DataAnnotations;
namespace Group2_FinalProject_API.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Genre { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        [MaxLength(100)]
        public string Director { get; set; } = string.Empty;

        [Range(1, 10)]
        public int YourRating {  get; set; } // 1-10
    }
}
