using Datalayer;
using Entities.Model;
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

        /// <summary>
        /// En metod som med hjälp av LINQ method syntax hämtar en utrustning 
        /// med ett specifikt namm, kategori, och slitage.
        /// Detta används för att kontrollera om en utrustning redan finns i databasen.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="category"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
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
        /// <summary>
        /// Metod som använder method syntax för att
        /// hämta all utrustning som är trasig eller saknad.
        /// </summary>
        /// <returns></returns>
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
