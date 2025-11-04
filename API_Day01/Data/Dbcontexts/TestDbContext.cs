using API_Day01.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Day01.Data.Dbcontexts
{
    public class TestDbContext : DbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TestDbContext).Assembly);
        }
        public DbSet<Courses> Courses { get; set; }
    }
}
