using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Member : User
    {
        [Key]
        public int MemberId { get; set; }
    
        public DateOnly DateofBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public bool PaymentStatus { get; set; }

        public ICollection<Participation> Participations { get; set; }
        public ICollection<EquipmentLoan> EquipmentLoans { get; set; }

    }
}
