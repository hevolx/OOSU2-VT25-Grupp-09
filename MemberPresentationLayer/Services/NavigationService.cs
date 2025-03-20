using Entities.Model;
using MemberPresentation.View;
using MemberPresentation.ViewModel;
using PresentationLayer.View;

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
        public void NavigateToMemberProfile()
        {
            MemberProfileView memberProfileView = new MemberProfileView();
            memberProfileView.ShowDialog();
        }
        public void NavigateToSpecificTrainingSession(TrainingSession trainingSession)
        {
            ParticipationViewModel.CurrentTrainingSession = trainingSession;
            ParticipationView participationView = new ParticipationView();
            participationView.ShowDialog();
        }
        public void ViewTrainingHistory()
        {
            TrainingHistoryView trainingHistoryView = new TrainingHistoryView();
            trainingHistoryView.ShowDialog();
        }

        public void NavigateToViewMembers()
        {
            ViewMembersView viewMembersView = new ViewMembersView();
            viewMembersView.ShowDialog();
        }
    }
}
