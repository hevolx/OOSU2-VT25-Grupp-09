using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    public class SportsystemContext : DbContext
    {
        //Skapar själva tabellerna i databasen
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<EquipmentLoan> EquipmentLoans { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Participation> Participations { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }
        //public DbSet<User> Users { get; set; }

        //Skapar en connection till databasen
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
               .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Sportsystem;Integrated Security=True");
            base.OnConfiguring(optionsBuilder);
        }


        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<Coach>().HasData(
        //        new Coach
        //        {
        //            CoachId = 1,  // Se till att detta matchar din ID-konfiguration
        //            FirstName = "Admin",
        //            LastName = "Coach",
        //            Specialization = "Fotboll",
        //            UserName = "Testuser1",
        //            Password = "TestPassword1" // OBS! Lösenord bör hashas i en riktig applikation
        //        }
        //    );
        //}

    }
}
