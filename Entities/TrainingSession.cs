using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class TrainingSession
    {

        [Key]
        public int TrainingSessionId { get; set; }
        public required string ActivityName { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        public required string Location { get; set; }

        public ICollection<Session>? Sessions { get; set; } // Join property
        public ICollection<Participation>? Participations { get; set; }

    }
}
