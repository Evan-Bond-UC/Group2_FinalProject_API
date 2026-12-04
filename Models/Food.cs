using System.ComponentModel.DataAnnotations;
namespace Group2_FinalProject_API.Models
{
    public enum MealOfTheDay
    {
        Breakfast,
        Lunch,
        Dinner
    }
    public class Food
    {
        public int Id { get; set; }

        public MealOfTheDay FavoriteMealOfTheDAy { get; set; }

        [Required, MaxLength(100)]
        public string MealDescription { get; set; } = string.Empty;

        public int Calories { get; set; }

        [Range(1, 5)]
        public int TasteRating { get; set; } // Rating out of 5

    }
}
