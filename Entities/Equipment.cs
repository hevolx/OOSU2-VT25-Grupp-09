using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Equipment
    {
        [Key]
        public int EquipmentID { get; set; }
        public required string EquipmentName { get; set; }
        public required string Category { get; set; }
        public required string EquipmentCondition { get; set; }
        public int Quantity { get; set; }

        public ICollection<EquipmentLoan>? EquipmentLoans { get; set; }
    }
}
