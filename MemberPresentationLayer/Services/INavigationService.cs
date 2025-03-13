using Entities.Model;

namespace MemberPresentationLayer.Services
{
    public interface INavigationService
    {
        void NavigateToMemberMeny();
        void NavigateToTrainingSession();

        void NavigateToSpecificTrainingSession(TrainingSession trainingSession);
    }
}
