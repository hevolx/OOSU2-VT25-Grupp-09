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
        void ViewTrainingHistory();


        void NavigateToViewMembers();

        void GoBack();

    }
}
