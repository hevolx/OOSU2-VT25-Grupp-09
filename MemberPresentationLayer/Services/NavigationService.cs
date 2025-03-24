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
            // Get the currently active window
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            // Create new window
            ListTrainingSessionView listTrainingSessionView = new ListTrainingSessionView();
            // Show new window
            listTrainingSessionView.Show();
            // Close the current window
            currentWindow?.Close();
        }
        public void NavigateToEquipmentLoan()
        {
            // Get the currently active window
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            // Create new window
            EquipmentLoanView equipmentLoanView = new EquipmentLoanView();
            // Show new window
            equipmentLoanView.Show();
            // Close the current window
            currentWindow?.Close();
        }
        public void NavigateToMemberProfile()
        {
            // Get the currently active window
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            // Create new window
            MemberProfileView memberProfileView = new MemberProfileView();
            // Show new window
            memberProfileView.Show();
            // Close the current window
            currentWindow?.Close();
        }
        public void NavigateToSpecificTrainingSession(TrainingSession trainingSession)
        {
            // Get the currently active window
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            // Set the context
            ParticipationViewModel.CurrentTrainingSession = trainingSession;
            // Create new window
            ParticipationView participationView = new ParticipationView();
            // Show new window
            participationView.Show();
            // Close the current window
            currentWindow?.Close();
        }
        public void NavigateToViewMembers()
        {
            // Get the currently active window
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            // Create new window
            ViewMembersView viewMembersView = new ViewMembersView();
            // Show new window
            viewMembersView.Show();
            // Close the current window
            currentWindow?.Close();
        }

        public void LogOut()
        {
            // Get the currently active window
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);

            // Clear the session
            SessionManagerService.Instance.CurrentUser = null;

            // Create new login window
            LogInView loginView = new LogInView();

            // Show the login view
            loginView.Show();

            // Close the current window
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
