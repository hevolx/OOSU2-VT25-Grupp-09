using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Participation
    {

        [Key]
        public int ParticipationId {  get; set; }


        [ForeignKey(nameof(MemberId))]
        public int MemberId {  get; set; }
        public Member Member { get; set; }

        [ForeignKey(nameof(TrainingSessionId))]
        public int TrainingSessionId {  get; set; }
        public TrainingSession TrainingSession { get; set; }
    }
}
