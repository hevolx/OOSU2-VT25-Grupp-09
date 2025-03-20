using Entities.Model;
using MemberPresentation.View;
using MemberPresentation.ViewModel;
using PresentationLayer.View;
using System.Windows;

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

        public void GoBack()
        {
            // Get active window (if any)
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);

            // Only incidued this part becaue TrainingHistoryViewModel doesnt want to close without bricking the pogram, still doesnt work properly
            if (currentWindow == null)
            {
                MessageBox.Show("No active window found to close.");
                return;
            }

            // If window, close + error message
            try
            {
                currentWindow.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while trying to close the window: {ex.Message}");
            }
        }


    }
}
