using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public class Participation
    {
        [Key]
        public int ParticipationId { get; set; }

        [ForeignKey(nameof(MemberId))]
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        [ForeignKey(nameof(TrainingSessionId))]
        public int TrainingSessionId { get; set; }
        public TrainingSession? TrainingSession { get; set; }

        public bool HasAttended { get; set; } = false;

        [NotMapped]
        public int Calories
        {
            get
            {
                if (TrainingSession == null || Member == null)
                {
                    return 0;
                }

                double metValue = (int)TrainingSession.Intensity; // Cast till int för att få intesivitets siffran av enumen "METValue"
                double weightKg = Member.Weight; // Medlemmens vikt
                double durationMinutes = TrainingSession.Duration; // Passet i minuter
                double durationHours = durationMinutes / 60.0; // Konverterar passet från minuter till timmar. Då det krävs för kalorikalkylationen

                // Calculate calories: MET × Weight (kg) × Duration (hours)
                double caloriesDouble = metValue * weightKg * durationHours;
                return (int)Math.Round(caloriesDouble);
            }
        }
    }
}
