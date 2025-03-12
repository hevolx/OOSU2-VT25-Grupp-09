using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface IEquipmentRepository : IRepository<Equipment>
    {
        void Update(Equipment equipment);

        Equipment GetEquipmentByNameAndCategory(string name, string category, string condition);
        IEnumerable<Equipment> GetUnavailableEquipment();
        IEnumerable<Equipment> GetBrokenEquipment();
        IEnumerable<Equipment> GetNewEquipment();
        IEnumerable<Equipment> GetUsedEquipment();
    }
}
