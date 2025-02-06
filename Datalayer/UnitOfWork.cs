using Datalayer.Repositories;
using Datalayer.Repositories.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace Datalayer
{
    /// <summary>
    ///  This class is used to access the storage in the application.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        // Properties
        protected SportsystemContext _context { get; }
        public ICoachRepository Coaches { get; private set; }
        public IMemberRepository Members { get; private set; }

        // Tom konstructpr
        public UnitOfWork()
            : this(new SportsystemContext())
        {
            Coaches = new CoachRepository(_context);
            Members = new MemberRepository(_context);
        }

        public UnitOfWork(SportsystemContext context)
        {
            _context = context;
        }

        // Methods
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
