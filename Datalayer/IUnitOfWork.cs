using Datalayer.Repositories.Interfaces;

namespace Datalayer
{
    public interface IUnitOfWork : IDisposable
    {
        ICoachRepository Coaches { get; }
        IMemberRepository Members { get; }

        int Save(); // saves the changes to the database.
    }
}
