using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Session
    {

        [Key]
        public int SessionId { get; set; }

        [ForeignKey(nameof(CoachId))]
        public int CoachId { get; set; }
        public Coach? Coach { get; set; }

        [ForeignKey(nameof(TrainingSessionId))]
        public int TrainingSessionId { get; set; }
        public TrainingSession? TrainingSession { get; set; }
    }
}
