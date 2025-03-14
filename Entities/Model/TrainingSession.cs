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
        public required string Location { get; set; }

        // Direkt relation till Coach
        [ForeignKey("CoachId")]
        public int CoachId { get; set; }
        public Coach? Coach { get; set; }

        public ICollection<Participation>? Participations { get; set; }

        // #TODO fixa detta
        //[NotMapped] // Detta gör att egenskapen inte lagras i databasen
        //public string StartDateTimeFormatted => $"{StartDate} {StartTime}";
    }
}
