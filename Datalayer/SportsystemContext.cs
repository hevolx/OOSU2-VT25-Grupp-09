using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    public class SportsystemContext : DbContext
    {
        public SportsystemContext(DbContextOptions<SportsystemContext> options)
        : base(options)
        {
        }
        // Override connection to the SQL database
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder
        //        .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Sportsystem;Integrated Security=True");
        //    base.OnConfiguring(optionsBuilder);
        //}

        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<TrainingPass> TraningPasses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coach>().ToTable("Coach");
            modelBuilder.Entity<Session>().ToTable("Session");
            modelBuilder.Entity<TrainingPass>().ToTable("TrainingPass");
            //Test data for the database

            modelBuilder.Entity<Coach>().HasData(
                new Coach
                {
                    CoachId = 1,
                    FirstName = "Johannes",
                    LastName = "Sahlin",
                    Password = "qwerty",
                    Specialization = "Trainer"
                },
                new Coach
                {
                    CoachId = 2,
                    FirstName = "Sam",
                    LastName = "Airey",
                    Password = "qwerty",
                    Specialization = "Trainer"
                });

            modelBuilder.Entity<TrainingPass>().HasData(
                new TrainingPass
                {
                    TrainingPassId = 1,
                    ActivityName = "Football",
                    //StartDate =
                    //EndDate =
                    Location = "Springfield"
                });

            //modelBuilder.Entity<Session>()
            //    .HasKey(s => new { s.TrainingPassId, s.CoachId });

            //modelBuilder.Entity<Session>()
            //    .HasOne(s => s.TrainingPassId)
            //    .WithMany(s => s.Session);

        }
    }
}
