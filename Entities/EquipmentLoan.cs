using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class EquipmentLoan
    {
        public int EquipmentLoanId {  get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public int EquipmentId { get; set; }
        public EquipmentLoan Equipment { get; set; }

        public int MemberId {  get; set; }
        public Member Member { get; set; }
    }
}
