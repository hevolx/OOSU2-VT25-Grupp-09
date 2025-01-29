using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    public class SportsystemContext : DbContext
    {
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<TrainingPass> TraningPasses { get; set; }


        // Override connection to the SQL database
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Blogging;Integrated Security=True");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Test data for the database
            modelBuilder.Entity<Coach>().HasData(
                new Coach
                {
                    Password = "qwerty",
                    Specialization = "Trainer"
                });
            //modelBuilder.Entity<Session>()
            //    .HasKey(s => new { s.TrainingPassId, s.CoachId });

            //modelBuilder.Entity<Session>()
            //    .HasOne(s => s.TrainingPassId)
            //    .WithMany(s => s.Session);

        }
    }
}
