using System.ComponentModel.DataAnnotations;
namespace Group2_FinalProject_API.Models
{
    public enum YearInProgram 
    {
        Freshman,
        Sophomore,
        Junior,
        Senior,
        Graduate
    }
    public class TeamMember
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        public DateTime Birthdate { get; set; }

        [Required, MaxLength(100)]
        public string CollegeProgram { get; set; } = string.Empty;

        public YearInProgram YearInProgram { get; set; }
    }
}
