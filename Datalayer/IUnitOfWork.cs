using Entities;

namespace Datalayer
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Coach> Coaches { get; }
        IRepository<TrainingSession> TrainingPasses { get; }
        IRepository<Session> Sessions { get; }
        int Save(); // saves the changes to the database.
    }
}
