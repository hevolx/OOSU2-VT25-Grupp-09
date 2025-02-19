using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Member : User
    {
        [Key]
        public int MemberId { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Email { get; set; }
        public bool PaymentStatus { get; set; }

        public ICollection<Participation>? Participations { get; set; }
        public ICollection<EquipmentLoan>? EquipmentLoans { get; set; }

    }
}
