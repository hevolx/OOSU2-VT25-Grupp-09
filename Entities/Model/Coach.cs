using Entities.Model.Entities.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public partial class Coach : User
    {
        [Key]
        public int CoachId { get; set; }

        public required string Specialization { get; set; }

        // Direkt relation till TrainingSession om du vill hålla reda på coachens pass
        [NotMapped] // Detta gör att egenskapen inte lagras i databasen
        public string FullName => $"{FirstName} {LastName}";
        public ICollection<TrainingSession>? TrainingSessions { get; set; }
    }
}
