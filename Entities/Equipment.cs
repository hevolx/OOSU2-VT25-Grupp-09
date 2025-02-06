using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Equipment
    {
        [Key]
        public int EquipmentID { get; set; }
      
        public string EquipmentName { get; set; }
        public string Category {  get; set; }
        public string EquipmentCondition {  get; set; }
        public int Quantity {  get; set; }

        public ICollection<EquipmentLoan> EquipmentLoans { get; set; }
    }
}
