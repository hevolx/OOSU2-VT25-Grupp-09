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
            memberMenuView.Show();
        }
        public void NavigateToTrainingSession()
        {
            ListTrainingSessionView listTrainingSessionView = new ListTrainingSessionView();
            listTrainingSessionView.Show();
        }
        public void NavigateToEquipmentLoan()
        {
            EquipmentLoanView equipmentLoanView = new EquipmentLoanView();
            equipmentLoanView.Show();
        }
        public void NavigateToMemberProfile()
        {
            MemberProfileView memberProfileView = new MemberProfileView();
            memberProfileView.Show();
        }
        public void NavigateToSpecificTrainingSession(TrainingSession trainingSession)
        {
            ParticipationViewModel.CurrentTrainingSession = trainingSession;
            ParticipationView participationView = new ParticipationView();
            participationView.Show();
        }
        public void NavigateToViewMembers()
        {
            ViewMembersView viewMembersView = new ViewMembersView();
            viewMembersView.Show();
        }

        public void LogOut()
        {
            // Get active window (if any)
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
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

        public void GoBack()
        {
            // Get active window (if any)
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);

            // Only included this part because TrainingHistoryViewModel doesn't want to close without bricking the program, still doesn't work properly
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
