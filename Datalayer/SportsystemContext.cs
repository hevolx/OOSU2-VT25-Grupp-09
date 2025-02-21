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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Equipment>().HasData(
                new Equipment
                {
                    EquipmentId = 1,
                    EquipmentName = "Fotboll",
                    Category = "Boll",
                    EquipmentCondition = "Ny",
                    Quantity = 3
                }
            );
            modelBuilder.Entity<Equipment>().HasData(
               new Equipment
               {
                   EquipmentId = 2,
                   EquipmentName = "Tennisboll",
                   Category = "Boll",
                   EquipmentCondition = "Ny",
                   Quantity = 2
               }
            );
            modelBuilder.Entity<Member>().HasData(
               new Member
               {
                   MemberId = 1,
                   FirstName = "Love",
                   LastName = "Holmgren",
                   UserName = "hevol",
                   Password = "password",
                   DateOfBirth = new DateTime(2003, 04, 01),
                   PhoneNumber = "0723123452",
                   Email = "dslr@gmail.com",
                   PaymentStatus = true
               }
            );
            modelBuilder.Entity<Coach>().HasData(
               new Coach
               {
                   CoachId = 1,
                   FirstName = "Sam",
                   LastName = "Airey",
                   UserName = "Sam333",
                   Password = "password",
                   Specialization = "Fotbollstränare"
               }
            );
            modelBuilder.Entity<TrainingSession>().HasData(
               new TrainingSession
               {
                   TrainingSessionId = 1,
                   ActivityName = "Fotboll",
                   StartDate = new DateTime(2024, 04, 05),
                   Location = "Göteborg",

               }
            );

        }
    }
}
