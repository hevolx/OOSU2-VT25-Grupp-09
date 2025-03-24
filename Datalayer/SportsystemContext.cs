using Entities.Model;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    public class SportsystemContext : DbContext
    {
        // Skapar själva tabellerna i databasen
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<EquipmentLoan> EquipmentLoans { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Participation> Participations { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }

        // Skapar en connection till databasen
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
               .UseSqlServer(@"Server=sqlutb2-db.hb.se,56077;Database=oosu2509;User Id=oosu2509;Password=YWC571;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Coach
            Coach coach1 = new Coach
            {
                CoachId = 1,
                FirstName = "John",
                LastName = "Doe",
                UserName = "johndoe",
                Password = "test",
                Specialization = "Fitness",
                UserPicture = "https://randomuser.me/api/portraits/men/40.jpg"
            };
            modelBuilder.Entity<Coach>().HasData(coach1);

            // Seed data for Equipment
            Equipment equipment1 = new Equipment
            {
                EquipmentId = 1,
                EquipmentName = "Treadmill",
                Category = "Cardio",
                EquipmentCondition = "Ny",
                Quantity = 5
            };
            modelBuilder.Entity<Equipment>().HasData(equipment1);



            // Seed data for TrainingSession
            TrainingSession trainingSession1 = new TrainingSession
            {
                TrainingSessionId = 1,
                ActivityName = "Morning Yoga",
                Intensity = METValue.Light,
                StartDate = new DateOnly(2023, 10, 1),
                StartTime = new TimeOnly(6, 0),
                EndTime = new TimeOnly(7, 0),
                Location = "Room A",
                Description = "Wake up and start your day with a relaxing yoga session",
                CoachId = coach1.CoachId // Use the seeded CoachId
            };
            modelBuilder.Entity<TrainingSession>().HasData(trainingSession1);
        }
    }
}
