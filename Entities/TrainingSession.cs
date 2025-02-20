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

        public ICollection<Session> Sessions { get; set; } // Join property
        public ICollection<Participation> Participations { get; set; }

    }
}
