using Entities;

namespace Datalayer
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Coach> Coaches { get; }
        
        int Save(); // saves the changes to the database.
    }
}
