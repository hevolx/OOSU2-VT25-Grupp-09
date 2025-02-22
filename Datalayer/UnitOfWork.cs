using Datalayer.Repositories;
using Datalayer.Repositories.Interfaces;

namespace Datalayer
{
    /// <summary>
    ///  Denna klass används för att komma åt lagringen i applikationen.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        //property för att som representerar databasen.
        protected SportsystemContext _context { get; }

        public ICoachRepository Coaches { get; private set; }
        public IMemberRepository Members { get; private set; }
        public IEquipmentRepository Equipment { get; private set; }
        public IEquipmentLoanRepository EquipmentLoan { get; private set; }

        // Anropar andra konstruktorn genom "this(new SportsystemContext()"
        // och skapar en ny instans av UnitOfWork med en ny databas.
        public UnitOfWork()
            : this(new SportsystemContext())
        {
            //var equipmentLoans = _context.EquipmentLoans.ToList();
            //_context.EquipmentLoans.RemoveRange(equipmentLoans);

            //var coaches = _context.Coaches.ToList();
            //_context.Coaches.RemoveRange(coaches);

            //var members = _context.Members.ToList();
            //_context.Members.RemoveRange(members);

            //var equipment = _context.Equipments.ToList();
            //_context.Equipments.RemoveRange(equipment);
            //_context.SaveChanges();
            Coaches = new CoachRepository(_context);
            Members = new MemberRepository(_context);
            Equipment = new EquipmentRepository(_context);
            EquipmentLoan = new EquipmentLoanRepository(_context);
        }

        // Konstruktor som tar emot en databas och sätter den till _context
        // Detta går så att databasen kan användas i UnitOfWork
        public UnitOfWork(SportsystemContext context)
        {
            _context = context;
        }

        //Metod som används för att släppa databasen när den inte längre används.
        public void Dispose()
        {
            _context.Dispose();
        }

        //Ser till att databasen faktiskt uppdateras när "Save()" anropas. Detta görs enbart här och inte i repositories
        public int Save()
        {
            return _context.SaveChanges();
        }
    }
}
