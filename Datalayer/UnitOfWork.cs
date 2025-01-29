using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Coach> Coaches { get; }
        IRepository<TrainingPass> TrainingPasses { get; }
        IRepository<Session> Sessions { get; }
        void Save(); // saves the changes to the database.
    }
    /// <summary>
    ///  This class is used to access the storage in the application.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DbContext _context; // DbContext instance used for database interactions

        /// <summary>
        ///  Create a new instance.
        /// </summary>
        public UnitOfWork(DbContext context) //Constructor initializing the UnitOfWork with the specified DbContext

        {
            _context = context;
            Coaches = new Repository<Coach>(_context);
            TrainingPasses = new Repository<TrainingPass>(_context);
            Sessions = new Repository<Session>(_context);
        }

        public IRepository<Coach> Coaches { get; private set; }
        public IRepository<TrainingPass> TrainingPasses { get; private set; }
        public IRepository<Session> Sessions { get; private set; }

        /// <summary>
        ///  Save the changes made. Does nothing in this case.
        /// </summary>
        public void Save()
        {
            return _context.SaveChanges();
        }
    }
}
