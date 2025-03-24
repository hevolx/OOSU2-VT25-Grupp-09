using CoachPresentation.View;
using CoachPresentation.ViewModel;
using Entities.Model;
using System.Windows;

namespace CoachPresentation.Services
{
    public class NavigationService : INavigationService
    {
        public void NavigateToEquipment()
        {
            // Get active window (if any)
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);

            // Create new window
            ManageEquipmentView manageEquipmentView = new ManageEquipmentView();

            // Show new window
            manageEquipmentView.Show();

            // Close the current window
            currentWindow?.Close();
        }
        public void NavigateToMembers()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            ManageMemberView memberView = new ManageMemberView();
            memberView.Show();
            currentWindow?.Close();
        }
        public void NavigateToTrainingSessions()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            ManageTrainingSessionsView trainingView = new ManageTrainingSessionsView();
            trainingView.ShowDialog();
            currentWindow?.Close();
        }
        public void NavigateToCoachMenu()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            CoachMenuView coachMenuView = new CoachMenuView();
            coachMenuView.Show();
            currentWindow?.Close();
        }
        public void NavigateToParticipations(TrainingSession trainingSession)
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            ParticipationViewModel.CurrentTrainingSession = trainingSession;
            ParticipationView participationView = new ParticipationView();
            participationView.ShowDialog();
            currentWindow?.Close();
        }

        public void LogOut()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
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
