using Datalayer;
using Entities;
namespace Businesslayer
{
    public class EquipmentController
    {
        private readonly IUnitOfWork _unitOfWork;

        public EquipmentController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public IEnumerable<Equipment> GetAllEquipment()
        {
            return _unitOfWork.Equipment.GetAll();
        }

        public void AddEquipment(Equipment equipment)
        {
            _unitOfWork.Equipment.Add(equipment);
            _unitOfWork.Save();
        }
        public Equipment GetEquipmentByNameAndCategory(string name, string category, string condition)
        {
            return _unitOfWork.Equipment.GetAll()
                .FirstOrDefault(e => e.EquipmentName == name
                                  && e.Category == category
                                  && e.EquipmentCondition == condition);
        }
        public void UpdateEquipmentWhenAdding(Equipment equipment)
        {
            _unitOfWork.Equipment.Update(equipment);
            _unitOfWork.Save();
        }
        public void UpdateEquipment(Equipment updateEquipment)
        {         
            _unitOfWork.Members.Get(updateEquipment.EquipmentId);
            _unitOfWork.Save();
        }
        public void RemoveEquipment(Equipment equipment)
        {
            _unitOfWork.Equipment.Remove(equipment);
            _unitOfWork.Save();
        }

        public IEnumerable<Equipment> GetUnavailableEquipment()
        {
            return _unitOfWork.Equipment.GetAll()
                .Where(e => e.EquipmentCondition == "Trasig" || e.EquipmentCondition == "Saknad")
                .ToList();
        }
        public string LoanEquipment(int memberId, int equipmentId, DateTime dueDate)
        {
            var equipment = _unitOfWork.Equipment.Get(equipmentId);
            if (equipment == null)
                return "Equipment not found.";

            if (equipment.Quantity <= 0)
                return "No available equipment for loan.";

            var loan = new EquipmentLoan
            {
                MemberId = memberId,
                EquipmentId = equipmentId,
                StartTime = DateTime.Now,
                EndTime = dueDate
            };

            _unitOfWork.EquipmentLoanRepository.Add(loan); // 🔹 Updated name
            equipment.Quantity--; // Reduce available quantity
            _unitOfWork.Save();

            return $"Loan successful. Due on {dueDate:yyyy-MM-dd}.";
        }

        public string ReturnEquipment(int loanId)
        {
            var loan = _unitOfWork.EquipmentLoanRepository.Get(loanId); // 🔹 Updated name
            if (loan == null)
                return "Loan record not found.";

            var equipment = _unitOfWork.Equipment.Get(loan.EquipmentId);
            if (equipment != null)
            {
                equipment.Quantity++; // Increase available quantity when returned
            }

            _unitOfWork.EquipmentLoanRepository.Remove(loan); // 🔹 Updated name
            _unitOfWork.Save();

            return "Equipment returned successfully.";
        }
    }
}
