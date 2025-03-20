using Entities.Model;

namespace CoachPresentation.Services
{
    public interface INavigationService
    {
        void NavigateToEquipment();
        void NavigateToMembers();
        void NavigateToTrainingSessions();
        void NavigateToCoachMenu();
        void NavigateToParticipations(TrainingSession trainingSession);
        void GoBack();
    }
}
