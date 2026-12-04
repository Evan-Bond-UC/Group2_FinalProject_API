using Microsoft.EntityFrameworkCore;

namespace Group2_FinalProject_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets and seed data get added in Step 5
    }
}
