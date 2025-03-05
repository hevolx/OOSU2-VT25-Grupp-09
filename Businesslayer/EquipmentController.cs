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

            // test if this works
            return _unitOfWork.Equipment.GetEquipmentByNameAndCategory(name, category, condition);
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
            return _unitOfWork.Equipment.GetUnavailableEquipment();
        }
        public IEnumerable<Equipment> GetBrokenEquipment()
        {
            return _unitOfWork.Equipment.GetBrokenEquipment();
        }
        public IEnumerable<Equipment> GetNewEquipment()
        {
            return _unitOfWork.Equipment.GetNewEquipment();
        }
        public IEnumerable<Equipment> GetUsedEquipment()
        {
            return _unitOfWork.Equipment.GetUsedEquipment();
        }
    }
}
