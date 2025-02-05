using Datalayer.Repositories.Interfaces;
using Datalayer.Repositories;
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
            Equipments = new EquipmentRepository(_context);
            EquipmentLoans = new EquipmentLoanRepository(_context);
            Members = new MemberRepository(_context);
            Participations = new ParticipationRepository(_context);
            Sessions = new SessionRepository(_context);
            TrainingSessions = new TrainingSessionRepository(_context);
            Users = new UserRepository(_context);
        }

        public ICoachRepository Coaches { get; private set; }
        public IEquipmentRepository Equipments { get; private set; }
        public IEquipmentLoanRepository EquipmentLoans { get; private set; }
        public IMemberRepository Members { get; private set; }
        public IParticipationRepository Participations { get; private set; }
        public ISessionRepository Sessions { get; private set; }
        public ITrainingSessionRepository TrainingSessions { get; private set; }
        public IUserRepository Users { get; private set; }

        IRepository<Coach> IUnitOfWork.Coaches => throw new NotImplementedException();
        IRepository<Equipment> IUnitOfWork.Equipments => throw new NotImplementedException();
        IRepository<EquipmentLoan> IUnitOfWork.EquipmentLoans => throw new NotImplementedException();
        IRepository<Member> IUnitOfWork.Members => throw new NotImplementedException();
        IRepository<Participation> IUnitOfWork.Participations => throw new NotImplementedException();
        IRepository<Session> IUnitOfWork.Sessions => throw new NotImplementedException();
        IRepository<TrainingSession> IUnitOfWork.TrainingSessions => throw new NotImplementedException();
        IRepository<User> IUnitOfWork.Users => throw new NotImplementedException();


        public int Save()
        {
            return _context.SaveChanges();
        }

        // Inte nödvändigt ifall using används
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
