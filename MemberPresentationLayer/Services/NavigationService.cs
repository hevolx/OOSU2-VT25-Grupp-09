using Entities.Model;
using MemberPresentation.View;
using MemberPresentation.ViewModel;

namespace MemberPresentation.Services
{
    public class NavigationService : INavigationService
    {
        public void NavigateToMemberMeny()
        {
            MemberMenuView memberMenuView = new MemberMenuView();
            memberMenuView.ShowDialog();
        }
        public void NavigateToTrainingSession()
        {
            ListTrainingSessionView listTrainingSessionView = new ListTrainingSessionView();
            listTrainingSessionView.ShowDialog();
        }
        public void NavigateToEquipmentLoan()
        {
            EquipmentLoanView equipmentLoanView = new EquipmentLoanView();
            equipmentLoanView.ShowDialog();
        }
        public void NavigateToSpecificTrainingSession(TrainingSession trainingSession)
        {
            ParticipationViewModel.CurrentTrainingSession = trainingSession;
            ParticipationView participationView = new ParticipationView();
            participationView.ShowDialog();
        }
    }
}
