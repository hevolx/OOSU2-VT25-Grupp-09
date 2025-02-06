using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class EquipmentLoan
    {

        [Key]
        public int EquipmentLoanId {  get; set; }
   

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }


        [ForeignKey(nameof(EquipmentId))]
        public int EquipmentId { get; set; }
        public Equipment Equipment { get; set; }


        [ForeignKey(nameof(MemberId))]
        public int MemberId {  get; set; }
        public Member Member { get; set; }
    }
}
