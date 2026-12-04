using System.ComponentModel.DataAnnotations;
namespace Group2_FinalProject_API.Models
{
    public class Hobby
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string HobbyName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string HobbyDescription { get; set;} = string.Empty;

        public int HoursPerWeek { get; set; }

        public bool IsOutdoor { get; set; }



    }
}
