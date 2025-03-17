using Entities.Model;

namespace MemberPresentation.Services
{
    public interface INavigationService
    {
        void NavigateToMemberMeny();
        void NavigateToTrainingSession();

        void NavigateToSpecificTrainingSession(TrainingSession trainingSession);
    }
}
