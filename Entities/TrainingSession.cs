using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class TrainingSession
    {

        [Key]      
        public int TrainingSessionId { get; set; }

        public string ActivityName { get; set; }
        public DateOnly StartDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public string Location { get; set; }

        // Direkt relation till Coach
        public int CoachId { get; set; }
        public Coach Coach { get; set; }

        public ICollection<Participation> Participations { get; set; }

    }
}
