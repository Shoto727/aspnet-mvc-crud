using DiaryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApp.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
        {
            
        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry { 
                    Id=1,
                    Title="Went hiking", 
                    Content="With Joe",
                    Created=DateTime.Now},
                new DiaryEntry
                {
                    Id = 2,
                    Title = "Went to the beach",
                    Content = "With Jane",
                    Created = DateTime.Now
                },
                new DiaryEntry
                {
                    Id = 3,
                    Title = "Went to the movies",
                    Content = "With Sam",
                    Created = DateTime.Now
                }
                );
        }
    }
}
