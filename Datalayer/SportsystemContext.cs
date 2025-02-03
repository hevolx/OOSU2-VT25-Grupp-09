using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    public class SportsystemContext : DbContext
    {
        
        // Override connection to the SQL database
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
               .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Sportsystem;Integrated Security=True");
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Coach> Coaches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coach>().HasData(
                new Coach
                {
                    CoachId = 1,  // Se till att detta matchar din ID-konfiguration
                    FirstName = "Admin",
                    LastName = "Coach",
                    Specialization = "Fotboll",
                    Username = "Testuser1",
                    Password = "TestPassword1" // OBS! Lösenord bör hashas i en riktig applikation
                }
            );
        }

    }
}
