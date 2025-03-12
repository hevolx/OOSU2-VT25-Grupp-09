using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public class EquipmentLoan
    {
        [Key]
        public int EquipmentLoanId { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartTime { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndTime { get; set; }

        [ForeignKey(nameof(EquipmentId))]
        public int EquipmentId { get; set; }
        public Equipment? Equipment { get; set; }

        [ForeignKey(nameof(MemberId))]
        public int MemberId { get; set; }
        public Member? Member { get; set; }
    }
}
