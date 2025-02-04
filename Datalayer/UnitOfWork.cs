using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    /// <summary>
    ///  This class is used to access the storage in the application.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SportsystemContext _context;
        

        public UnitOfWork(SportsystemContext context)
        {
            _context = context;
            Coaches = new CoachRepository(_context);
            
        }

        public ICoachRepository Coaches { get; private set; }

        IRepository<Coach> IUnitOfWork.Coaches => throw new NotImplementedException();

        
        public void Dispose()
        {
            _context.Dispose();
        }

        //Ser till att databasen faktiskt uppdateras när "Save()" anropas.
        public int Save()
        {
            return _context.SaveChanges();
        }
    }
}
