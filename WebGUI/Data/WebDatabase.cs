using Datalayer;
using Entities.Model;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace WebGUI.Data
{
    /// <summary>
    /// Ersätter skolans SQL Server med en SQLite-databas som ligger i webbläsarens minne.
    /// Databasen skapas från samma modell (SportsystemContext) och fylls med demodata.
    /// Den lever så länge fliken är öppen och nollställs när sidan laddas om.
    /// </summary>
    public static class WebDatabase
    {
        // Hålls öppen under hela sessionen, annars försvinner minnesdatabasen
        private static SqliteConnection? _connection;

        public static void Initialize()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            SportsystemContext.Configure = options => options.UseSqlite(_connection);

            using SportsystemContext context = new SportsystemContext();
            context.Database.EnsureCreated(); // Skapar tabellerna och HasData (John Doe, Treadmill, Morning Yoga)
            Seed(context);
        }

        /// <summary>
        /// Demodata så att alla vyer har något att visa. Datumen räknas från dagens
        /// datum, så att filtren Daily/Weekly/Monthly och träningshistoriken fungerar.
        /// </summary>
        private static void Seed(SportsystemContext context)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            Coach emma = new Coach
            {
                FirstName = "Emma",
                LastName = "Berg",
                UserName = "emmab",
                Password = "test",
                Specialization = "Yoga",
                UserPicture = "https://randomuser.me/api/portraits/women/44.jpg"
            };
            context.Coaches.Add(emma);

            Member alice = NewMember("Alice", "Johnson", "alicej", "password123", "alice@example.com", "0701234567", new DateTime(1990, 1, 1), 70.5, true, 40, "women/40");
            Member erik = NewMember("Erik", "Svensson", "eriks", "test", "erik@example.com", "0702345678", new DateTime(1985, 6, 12), 82, true, 30, "men/32");
            Member maja = NewMember("Maja", "Holm", "majah", "test", "maja@example.com", "0703456789", new DateTime(1998, 3, 24), 64, false, 10, "women/65");
            Member omar = NewMember("Omar", "Ali", "omara", "test", "omar@example.com", "0704567890", new DateTime(1993, 11, 2), 77, true, 10, "men/75");
            context.Members.AddRange(alice, erik, maja, omar);

            Equipment ball = NewEquipment("Fotboll", "Fotboll", "Ny", 10);
            context.Equipments.AddRange(
                ball,
                NewEquipment("Handboll", "Handboll", "Använd", 6),
                NewEquipment("Hockeyklubba", "Ishockey", "Trasig", 3),
                NewEquipment("Målvaktshandskar", "Fotboll", "Saknad", 2),
                NewEquipment("Puck", "Ishockey", "Ny", 25));

            context.SaveChanges();

            Coach john = context.Coaches.Single(c => c.UserName == "johndoe");
            Equipment treadmill = context.Equipments.Single(e => e.EquipmentName == "Treadmill");
            TrainingSession morningYoga = context.TrainingSessions.Single(t => t.ActivityName == "Morning Yoga");

            TrainingSession spinning = NewSession("Spinning", METValue.Intense, today.AddDays(-14), new TimeOnly(18, 0), new TimeOnly(19, 0), "Room B", "High tempo cycling to energizing music", john);
            TrainingSession pilates = NewSession("Pilates", METValue.Moderate, today.AddDays(-7), new TimeOnly(17, 0), new TimeOnly(18, 0), "Room A", "Core strength and posture", emma);
            TrainingSession hiit = NewSession("HIIT", METValue.Intense, today.AddDays(-2), new TimeOnly(7, 0), new TimeOnly(7, 45), "Gym hall", "Short intervals with maximum effort", john);
            TrainingSession yogaFlow = NewSession("Yoga Flow", METValue.Light, today, new TimeOnly(12, 0), new TimeOnly(13, 0), "Room A", "Calm flow for all levels", emma);
            TrainingSession crossfit = NewSession("Crossfit", METValue.Intense, today.AddDays(2), new TimeOnly(18, 0), new TimeOnly(19, 0), "Gym hall", "Functional strength training", john);
            TrainingSession boxing = NewSession("Boxing", METValue.Moderate, today.AddDays(5), new TimeOnly(19, 0), new TimeOnly(20, 0), "Room C", "Technique and conditioning", john);
            TrainingSession stretch = NewSession("Stretch & Relax", METValue.Light, today.AddDays(9), new TimeOnly(8, 0), new TimeOnly(9, 0), "Room A", "Mobility and stretching", emma);
            context.TrainingSessions.AddRange(spinning, pilates, hiit, yogaFlow, crossfit, boxing, stretch);
            context.SaveChanges();

            context.Participations.AddRange(
                NewParticipation(alice, morningYoga, true),
                NewParticipation(alice, spinning, true),
                NewParticipation(alice, pilates, true),
                NewParticipation(alice, hiit, true),
                NewParticipation(alice, crossfit, false),
                NewParticipation(erik, spinning, true),
                NewParticipation(erik, hiit, true),
                NewParticipation(erik, yogaFlow, true),
                NewParticipation(erik, crossfit, false),
                NewParticipation(maja, pilates, true),
                NewParticipation(maja, boxing, false),
                NewParticipation(omar, hiit, true),
                NewParticipation(omar, stretch, false));

            context.EquipmentLoans.AddRange(
                new EquipmentLoan { Member = alice, Equipment = ball, StartTime = DateTime.Today.AddDays(-3), EndTime = DateTime.Today.AddDays(4) },
                new EquipmentLoan { Member = alice, Equipment = treadmill, StartTime = DateTime.Today.AddDays(1), EndTime = DateTime.Today.AddDays(2) },
                new EquipmentLoan { Member = erik, Equipment = ball, StartTime = DateTime.Today, EndTime = DateTime.Today.AddDays(7) });

            context.SaveChanges();
        }

        private static Member NewMember(string firstName, string lastName, string userName, string password, string email,
            string phoneNumber, DateTime dateOfBirth, double weight, bool paymentStatus, int points, string picture)
        {
            return new Member
            {
                FirstName = firstName,
                LastName = lastName,
                UserName = userName,
                Password = password,
                Email = email,
                PhoneNumber = phoneNumber,
                DateOfBirth = dateOfBirth,
                Weight = weight,
                PaymentStatus = paymentStatus,
                Points = points,
                UserPicture = $"https://randomuser.me/api/portraits/{picture}.jpg"
            };
        }

        private static Equipment NewEquipment(string name, string category, string condition, int quantity)
        {
            return new Equipment
            {
                EquipmentName = name,
                Category = category,
                EquipmentCondition = condition,
                Quantity = quantity
            };
        }

        private static TrainingSession NewSession(string activityName, METValue intensity, DateOnly date, TimeOnly start,
            TimeOnly end, string location, string description, Coach coach)
        {
            return new TrainingSession
            {
                ActivityName = activityName,
                Intensity = intensity,
                StartDate = date,
                StartTime = start,
                EndTime = end,
                Location = location,
                Description = description,
                CoachId = coach.CoachId
            };
        }

        private static Participation NewParticipation(Member member, TrainingSession session, bool hasAttended)
        {
            return new Participation
            {
                MemberId = member.MemberId,
                TrainingSessionId = session.TrainingSessionId,
                HasAttended = hasAttended
            };
        }
    }
}
