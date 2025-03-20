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
        // public DbSet<User> Users { get; set; }

        // Skapar en connection till databasen
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
               .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Sportsystem;Integrated Security=True");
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
                Specialization = "Fitness"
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

            // Seed data for Member
            Member member1 = new Member
            {
                MemberId = 1,
                FirstName = "Alice",
                LastName = "Johnson",
                UserName = "alicej",
                Password = "password123",
                DateOfBirth = new DateTime(1990, 1, 1),
                PhoneNumber = "1234567890",
                Email = "alice@example.com",
                PaymentStatus = true,
                Weight = 70.5,
                Points = 0  // Initialize points to 0
            };
            modelBuilder.Entity<Member>().HasData(member1);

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

            // Seed data for EquipmentLoan
            EquipmentLoan equipmentLoan1 = new EquipmentLoan
            {
                EquipmentLoanId = 1,
                StartTime = new DateTime(2023, 10, 1, 9, 0, 0),
                EndTime = new DateTime(2023, 10, 1, 10, 0, 0),
                EquipmentId = equipment1.EquipmentId, // Use the seeded EquipmentId
                MemberId = member1.MemberId // Use the seeded MemberId
            };
            modelBuilder.Entity<EquipmentLoan>().HasData(equipmentLoan1);

            // Seed data for Participation
            Participation participation1 = new Participation
            {
                ParticipationId = 1,
                MemberId = member1.MemberId, // Use the seeded MemberId
                TrainingSessionId = trainingSession1.TrainingSessionId // Use the seeded TrainingSessionId
            };
            modelBuilder.Entity<Participation>().HasData(participation1);
        }
    }
}
