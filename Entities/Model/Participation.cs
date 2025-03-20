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
        public int Calories { get; }
    }
}
