using Group2_FinalProject_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Group2_FinalProject_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<TeamMember> Members { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }
        public DbSet<Food> Foods {  get; set; }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<TeamMember>()
                .Property(t => t.YearInProgram)
                .HasConversion<string>();
            modelBuilder.Entity<Food>()
                .Property(f => f.FavoriteMealOfTheDay)
                .HasConversion<string>();


            // TeamMembers 
            modelBuilder.Entity<TeamMember>().HasData(
                new TeamMember { Id = 1, FullName = "Ryan Griffin", Birthdate = new DateTime(2001, 8, 10), CollegeProgram = "Game Development and Simulation", YearInProgram = YearInProgram.Junior },
                new TeamMember { Id = 2, FullName = "Brody Gehring", Birthdate = new DateTime(2006, 5, 31), CollegeProgram = "Information Technology", YearInProgram = YearInProgram.Sophomore },
                new TeamMember { Id = 3, FullName = "Billy Club", Birthdate = new DateTime(2002, 2, 12), CollegeProgram = "Software Development", YearInProgram = YearInProgram.Sophomore},
                new TeamMember { Id = 4, FullName = "Betty Clair", Birthdate = new DateTime(2003, 3, 4), CollegeProgram = "Information Technology", YearInProgram = YearInProgram.Senior },
                new TeamMember { Id = 5, FullName = "Evan Bond", Birthdate = new DateTime(2000, 7, 26), CollegeProgram = "Information Technology", YearInProgram = YearInProgram.Sophomore },
                new TeamMember { Id = 6, FullName = "Jordan Lee", Birthdate = new DateTime(2004, 9, 22), CollegeProgram = "Cybersecurity", YearInProgram = YearInProgram.Freshman }
                );

            // Hobbies
            modelBuilder.Entity<Hobby>().HasData(
                new Hobby { Id = 1, HobbyName = "Basketball", HobbyCategory = "Sports", HoursPerWeek = 5, IsOutdoor = false },
                new Hobby { Id = 2, HobbyName = "Video Games", HobbyCategory = "Gaming", HoursPerWeek = 12, IsOutdoor = false },
                new Hobby { Id = 3, HobbyName = "Running", HobbyCategory = "Sports", HoursPerWeek = 5, IsOutdoor = true},
                new Hobby { Id = 4, HobbyName = "Painting", HobbyCategory = "Art", HoursPerWeek = 7, IsOutdoor = false},
                new Hobby { Id = 5, HobbyName = "Shooting", HobbyCategory = "Sports", HoursPerWeek = 1, IsOutdoor = true },
                new Hobby { Id = 6, HobbyName = "Hiking", HobbyCategory = "Sports", HoursPerWeek = 3, IsOutdoor = true }

                );
            // Food
            modelBuilder.Entity<Food>().HasData(
                new Food { Id = 1, FavoriteMealOfTheDay = MealOfTheDay.Breakfast, MealDescription = "Scrambled Eggs", Calories = 91, TasteRating = 3 },
                new Food { Id = 2, FavoriteMealOfTheDay = MealOfTheDay.Lunch, MealDescription = "Turkey Sandwich", Calories = 250, TasteRating = 4 },
                new Food { Id = 3, FavoriteMealOfTheDay = MealOfTheDay.Dinner, MealDescription = "Steaks", Calories = 140, TasteRating = 5 },
                new Food { Id = 4, FavoriteMealOfTheDay = MealOfTheDay.Lunch, MealDescription = "Peanut Butter & Jelly", Calories = 400, TasteRating = 3},
                new Food { Id = 5, FavoriteMealOfTheDay = MealOfTheDay.Dinner, MealDescription = "Burger", Calories = 520, TasteRating = 4 },
                new Food { Id = 6, FavoriteMealOfTheDay = MealOfTheDay.Breakfast, MealDescription = "Cereal", Calories = 200, TasteRating = 3}
                );
            // Movies
            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Title = "Interstellar", Genre = "Sci Fi", ReleaseYear = 2014, Director = "Christopher Nolan", YourRating = 10},
                new Movie { Id = 2, Title = "Superman", Genre = "Super Hero", ReleaseYear = 2026, Director = "James Gunn", YourRating = 9 },
                new Movie { Id = 3, Title = "Spider Man: Brand New Day", Genre = "Super Hero", ReleaseYear = 2026, Director = "Destin Daniel Cretton", YourRating = 8 },
                new Movie { Id = 4, Title = "The Odyssey", Genre = "Action & Adventure", ReleaseYear = 2026, Director = "Christopher Nolan", YourRating = 9 },
                new Movie { Id = 5, Title = "Obsession", Genre = "Horror", ReleaseYear = 2026, Director = "Curry Barker", YourRating = 8 },
                new Movie { Id = 6, Title = "Project Hail Mary", Genre = "Sci Fi", ReleaseYear = 2026, Director = "Phil Lord", YourRating = 8 }
                );
        }
    }
}
