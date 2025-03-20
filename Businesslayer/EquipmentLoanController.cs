using Datalayer;
using Entities.Model;
namespace Businesslayer
{
    public class EquipmentLoanController
    {
        private readonly IUnitOfWork _unitOfWork;

        public EquipmentLoanController()
        {
            _unitOfWork = new UnitOfWork();
        }

        /// <summary>
        /// Klasspecifik metod som hämtar alla utrustningslån
        /// </summary>
        /// <returns></returns>
        public IEnumerable<EquipmentLoan> GetAllEquipmentLoan(Member currentMember)
        {
            return _unitOfWork.EquipmentLoan.GetAllEquipmentLoansWithMember(currentMember);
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
