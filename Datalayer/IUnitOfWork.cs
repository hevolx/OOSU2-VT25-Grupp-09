using Datalayer.Repositories.Interfaces;

namespace Datalayer
{
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Specifika klass-repositories som deklareras och används för att utföra specifika operationer
        /// </summary>
        ICoachRepository Coaches { get; }
        IMemberRepository Members { get; }
        IEquipmentRepository Equipment { get; }
        IEquipmentLoanRepository EquipmentLoan { get; }
        ITrainingSessionRepository TrainingSessions { get; }
        IParticipationRepository Participations { get; }

        // Sparar ändringar till databasen
        int Save();
    }
}
