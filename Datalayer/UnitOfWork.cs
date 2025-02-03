using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    /// <summary>
    ///  This class is used to access the storage in the application.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SportsystemContext _context; // DbContext instance used for database interactions

        /// <summary>
        ///  Create a new instance.
        /// </summary>
        public UnitOfWork(SportsystemContext context) //Constructor initializing the UnitOfWork with the specified DbContext

        {
            _context = context;
            Coaches = new Repository<Coach>(_context);
            TrainingPasses = new Repository<TrainingSession>(_context);
            Sessions = new Repository<Session>(_context);
        }

        public IRepository<Coach> Coaches { get; private set; }
        public IRepository<TrainingSession> TrainingPasses { get; private set; }
        public IRepository<Session> Sessions { get; private set; }

        /// <summary>
        ///  Save the changes made. Does nothing in this case.
        /// </summary>
        public int Save()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
