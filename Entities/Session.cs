using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Session
    {
        public int SessionId { get; set; }
        [Key]


        public int CoachId {  get; set; }


        public Coach Coach { get; set; }

        [ForeignKey(nameof(TrainingSessionId))]
        public int TrainingSessionId {  get; set; }
     
        public TrainingSession TrainingSession { get; set; }
     





    }
}
