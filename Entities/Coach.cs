using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Coach : User
    {
        [Key]
        public int CoachId { get; set; }
        public required string Specialization { get; set; }
        public ICollection<Session>? Sessions { get; set; } // Join property
    }
}
