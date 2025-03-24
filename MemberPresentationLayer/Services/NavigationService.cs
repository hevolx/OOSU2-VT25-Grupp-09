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
            // Get active window (if any)
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);

            // Create new window
            MemberMenuView memberMenuView = new MemberMenuView();

            // Show new window
            memberMenuView.Show();

            // Close the current window
            currentWindow?.Close();
        }
        public void NavigateToTrainingSession()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            ListTrainingSessionView listTrainingSessionView = new ListTrainingSessionView();
            listTrainingSessionView.Show();
            currentWindow?.Close();
        }
        public void NavigateToEquipmentLoan()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            EquipmentLoanView equipmentLoanView = new EquipmentLoanView();
            equipmentLoanView.Show();
            currentWindow?.Close();
        }
        public void NavigateToMemberProfile()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            MemberProfileView memberProfileView = new MemberProfileView();
            memberProfileView.Show();
            currentWindow?.Close();
        }
        public void NavigateToSpecificTrainingSession(TrainingSession trainingSession)
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            ParticipationViewModel.CurrentTrainingSession = trainingSession;
            ParticipationView participationView = new ParticipationView();
            participationView.Show();
            currentWindow?.Close();
        }
        public void NavigateToViewMembers()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            ViewMembersView viewMembersView = new ViewMembersView();
            viewMembersView.Show();
            currentWindow?.Close();
        }

        public void LogOut()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            SessionManagerService.Instance.CurrentUser = null;
            LogInView loginView = new LogInView();
            loginView.Show();
            if (currentWindow != null)
            {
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
}
