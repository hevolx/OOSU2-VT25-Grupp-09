using Entities.Model;

namespace MemberPresentation.Services
{
    public interface INavigationService
    {
        void NavigateToMemberMeny();
        void NavigateToTrainingSession();
        void NavigateToEquipmentLoan();
        void NavigateToMemberProfile();
        void NavigateToSpecificTrainingSession(TrainingSession trainingSession);
        void NavigateToViewMembers();
        void GoBack();
        void LogOut();

    }
}
