using Entities.Model.Entities.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public partial class Member : User
    {
        [Key]
        public int MemberId { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfBirth;

        public required string PhoneNumber;

        public required string Email;

        public bool PaymentStatus;

        [NotMapped] // Detta gör att egenskapen inte lagras i databasen
        public string FullName => $"{FirstName} {LastName}";
        public ICollection<Participation>? Participations { get; set; }
        public ICollection<EquipmentLoan>? EquipmentLoans { get; set; }

    }
}
