using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Coach : User
    {
        [Key]
        public int CoachId { get; set; }
        public string Specialization { get; set; }

        // Direkt relation till TrainingSession om du vill hålla reda på coachens pass
        public ICollection<TrainingSession> TrainingSessions { get; set; }
    }
}
