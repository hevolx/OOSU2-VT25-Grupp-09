using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Session
    {
        public int TrainingPassId { get; set; }
        public virtual TrainingPass TrainingPass { get; set; }
        public int CoachId { get; set; }
        public virtual Coach Coach { get; set; }
    }
}
