using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface IEquipmentRepository : IRepository<Equipment>
    {
        void Update(Equipment equipment);
    }
}
