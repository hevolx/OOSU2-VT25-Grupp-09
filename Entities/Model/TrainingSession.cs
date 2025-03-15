using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public class TrainingSession
    {

        [Key]
        public int TrainingSessionId { get; set; }

        public string ActivityName { get; set; }
        public DateOnly StartDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public required string Location { get; set; }
        public string Description { get; set; } = string.Empty; // Lade till ett defaultvärde för att undvika null-värden

        // Direkt relation till Coach
        [ForeignKey("CoachId")]
        public int CoachId { get; set; }
        public Coach? Coach { get; set; }

        public required METValue Intensity { get; set; }

        public ICollection<Participation>? Participations { get; set; }

        [NotMapped]
        public string TimeRange => $"{StartTime} - {EndTime}";

        /// <summary>
        /// Duration är en int som representerar passets längd i minuter
        /// Används för att visa passet i gränssnittet för användaren (medlemmen)
        /// </summary>
        [NotMapped]
        public int Duration
        {
            get
            {
                // Tidsdifferensen mellan EndTime och StartTime blir passets längd
                TimeSpan difference = EndTime.ToTimeSpan() - StartTime.ToTimeSpan();

                // Konvertera TimeSpan till TimeOnly
                return (int)difference.TotalMinutes;
            }
        }
    }
}
