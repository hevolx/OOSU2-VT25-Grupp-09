using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Member : Person
    {
        public int MemberId {  get; set; }
        public DateTime DateofBirth { get; set; }
        public string PhoneNumber {  get; set; }
        public string Email { get; set; }
        public bool PaymentStatus {  get; set; }

        public ICollection<Participation> Participations { get; set; }
        public ICollection<EquipmentLoan> EquipmentLoans { get; set;}

    }
}
