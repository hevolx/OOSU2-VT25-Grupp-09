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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Equipment>().HasData(
                new Equipment
                {
                    EquipmentID = 1,
                    EquipmentName = "Fotboll",
                    Category = "Boll",
                    EquipmentCondition = "Ny",
                    Quantity = 3
                }
            );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
               .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Sportsystem;Integrated Security=True");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
