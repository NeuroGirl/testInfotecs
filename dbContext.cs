using Microsoft.EntityFrameworkCore;
using TestInfotecs.Models;

namespace TestInfotecs
{
    public class TestInfotecsDbContext : DbContext
    {
        public DbSet<Values> Values { get; set; }
        public DbSet<Models.Results> Results { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Username=postgres;Password=password;Database=TestInfotecs;");
        }
    }
}