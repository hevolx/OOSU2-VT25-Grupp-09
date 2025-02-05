using Datalayer.Repositories.Interfaces;
using Entities;

namespace Datalayer
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Coach> Coaches { get; }
        IRepository<Equipment> Equipments { get; }
        IRepository<EquipmentLoan> EquipmentLoans { get; }
        IRepository<Member> Members { get; }
        IRepository<Participation> Participations { get; }
        IRepository<TrainingSession> TrainingSessions { get; }
        IRepository<Session> Sessions { get; }
        IRepository<User> Users { get; }

        int Save(); // saves the changes to the database.
        void Dispose();
    }
}
