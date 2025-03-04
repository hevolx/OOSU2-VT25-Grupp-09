using Datalayer;
using Entities;
namespace Businesslayer
{
    public class EquipmentLoanController
    {
        private readonly IUnitOfWork _unitOfWork;

        public EquipmentLoanController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public IEnumerable<EquipmentLoan> GetAllEquipmentLoan()
        {
            return _unitOfWork.EquipmentLoan.GetAllEquipmentLoansWithMember();
        }

        // Tanken med denna metod är att i EquipmentLoanView
        public void AddEquipmentLoan(EquipmentLoan equipmentLoan)
        {
            _unitOfWork.EquipmentLoan.Add(equipmentLoan);
            _unitOfWork.Save();
        }
        public void RemoveEquipmentLoan(EquipmentLoan equipmentLoan)
        {
            _unitOfWork.EquipmentLoan.Remove(equipmentLoan);
            _unitOfWork.Save();
        }
    }
}
