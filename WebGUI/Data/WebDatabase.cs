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
            context.Database.EnsureCreated(); // Skapar tabellerna och HasData (en coach, ett redskap, ett pass)
            Seed(context);
        }

        /// <summary>
        /// Demodata så att alla vyer har något att visa. Datumen räknas från dagens
        /// datum, så att filtren Daily/Weekly/Monthly och träningshistoriken fungerar.
        /// Testkonton: coach dcarter / coach123 och medlem ebrooks / member123.
        /// </summary>
        private static void Seed(SportsystemContext context)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            // Raderna från HasData i SportsystemContext görs om till verklighetstrogen testdata
            Coach daniel = context.Coaches.Single(c => c.UserName == "johndoe");
            daniel.FirstName = "Daniel";
            daniel.LastName = "Carter";
            daniel.UserName = "dcarter";
            daniel.Password = "coach123";
            daniel.Specialization = "Strength & Conditioning";
            daniel.UserPicture = "https://randomuser.me/api/portraits/men/32.jpg";

            Equipment treadmill = context.Equipments.Single(e => e.EquipmentName == "Treadmill");
            treadmill.Category = "Cardio";
            treadmill.EquipmentCondition = "New";
            treadmill.Quantity = 4;

            TrainingSession morningYoga = context.TrainingSessions.Single(t => t.ActivityName == "Morning Yoga");
            morningYoga.StartDate = today.AddDays(-21);
            morningYoga.StartTime = new TimeOnly(6, 30);
            morningYoga.EndTime = new TimeOnly(7, 30);
            morningYoga.Location = "Studio 1";
            morningYoga.Description = "Gentle vinyasa to wake up the body before work";

            Coach sophie = NewCoach("Sophie", "Turner", "sturner", "Yoga & Mobility", "women/44");
            Coach marcus = NewCoach("Marcus", "Reed", "mreed", "Boxing", "men/52");
            context.Coaches.AddRange(sophie, marcus);

            Member emily = NewMember("Emily", "Brooks", "ebrooks", "member123", "emily.brooks@example.com", "0731842265", new DateTime(1994, 4, 17), 63.5, true, 40, "women/68");
            Member james = NewMember("James", "Whitfield", "jwhitfield", "member123", "james.whitfield@example.com", "0709218834", new DateTime(1988, 9, 3), 84, true, 30, "men/75");
            Member olivia = NewMember("Olivia", "Hart", "ohart", "member123", "olivia.hart@example.com", "0762450917", new DateTime(2000, 1, 28), 58, false, 10, "women/21");
            Member noah = NewMember("Noah", "Bennett", "nbennett", "member123", "noah.bennett@example.com", "0725573108", new DateTime(1991, 11, 12), 79, true, 20, "men/11");
            Member grace = NewMember("Grace", "Patel", "gpatel", "member123", "grace.patel@example.com", "0738864021", new DateTime(1997, 6, 5), 66, false, 0, "women/90");
            context.Members.AddRange(emily, james, olivia, noah, grace);

            Equipment football = NewEquipment("Football", "Football", "New", 12);
            Equipment kettlebell = NewEquipment("Kettlebell 16 kg", "Cardio", "Used", 8);
            context.Equipments.AddRange(
                football,
                kettlebell,
                NewEquipment("Handball", "Handball", "Used", 6),
                NewEquipment("Hockey stick", "Ice hockey", "Broken", 3),
                NewEquipment("Goalkeeper gloves", "Football", "Missing", 2),
                NewEquipment("Puck", "Ice hockey", "New", 25),
                NewEquipment("Jump rope", "Cardio", "New", 15));

            context.SaveChanges();

            TrainingSession spinning = NewSession("Spinning", METValue.Intense, today.AddDays(-14), new TimeOnly(18, 0), new TimeOnly(19, 0), "Cycle studio", "High-tempo indoor cycling with interval climbs", daniel);
            TrainingSession pilates = NewSession("Pilates", METValue.Moderate, today.AddDays(-7), new TimeOnly(17, 30), new TimeOnly(18, 30), "Studio 1", "Core strength, posture and controlled breathing", sophie);
            TrainingSession hiit = NewSession("HIIT", METValue.Intense, today.AddDays(-2), new TimeOnly(7, 0), new TimeOnly(7, 45), "Main gym", "Short all-out intervals with bodyweight and kettlebells", daniel);
            TrainingSession yogaFlow = NewSession("Yoga Flow", METValue.Light, today, new TimeOnly(12, 0), new TimeOnly(13, 0), "Studio 1", "A calm lunchtime flow for all levels", sophie);
            TrainingSession strength = NewSession("Strength Basics", METValue.Moderate, today.AddDays(2), new TimeOnly(18, 0), new TimeOnly(19, 0), "Main gym", "Squat, deadlift and press technique for beginners", daniel);
            TrainingSession boxing = NewSession("Boxing Fundamentals", METValue.Intense, today.AddDays(5), new TimeOnly(19, 0), new TimeOnly(20, 0), "Studio 2", "Footwork, combinations and pad work", marcus);
            TrainingSession mobility = NewSession("Mobility & Stretch", METValue.Light, today.AddDays(9), new TimeOnly(8, 0), new TimeOnly(9, 0), "Studio 1", "Joint mobility and deep stretching", sophie);
            context.TrainingSessions.AddRange(spinning, pilates, hiit, yogaFlow, strength, boxing, mobility);
            context.SaveChanges();

            context.Participations.AddRange(
                NewParticipation(emily, morningYoga, true),
                NewParticipation(emily, spinning, true),
                NewParticipation(emily, pilates, true),
                NewParticipation(emily, hiit, true),
                NewParticipation(emily, strength, false),
                NewParticipation(james, spinning, true),
                NewParticipation(james, hiit, true),
                NewParticipation(james, yogaFlow, true),
                NewParticipation(james, boxing, false),
                NewParticipation(olivia, pilates, true),
                NewParticipation(olivia, mobility, false),
                NewParticipation(noah, hiit, true),
                NewParticipation(noah, spinning, true),
                NewParticipation(noah, strength, false));

            context.EquipmentLoans.AddRange(
                new EquipmentLoan { Member = emily, Equipment = kettlebell, StartTime = DateTime.Today.AddDays(-3), EndTime = DateTime.Today.AddDays(4) },
                new EquipmentLoan { Member = emily, Equipment = treadmill, StartTime = DateTime.Today.AddDays(1), EndTime = DateTime.Today.AddDays(2) },
                new EquipmentLoan { Member = james, Equipment = football, StartTime = DateTime.Today, EndTime = DateTime.Today.AddDays(7) });

            context.SaveChanges();
        }

        private static Coach NewCoach(string firstName, string lastName, string userName, string specialization, string picture)
        {
            return new Coach
            {
                FirstName = firstName,
                LastName = lastName,
                UserName = userName,
                Password = "coach123",
                Specialization = specialization,
                UserPicture = $"https://randomuser.me/api/portraits/{picture}.jpg"
            };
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
