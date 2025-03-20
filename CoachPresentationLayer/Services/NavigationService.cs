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
            ManageEquipmentView equipmentView = new ManageEquipmentView();
            equipmentView.Show();
        }

        public void NavigateToMembers()
        {
            ManageMemberView memberView = new ManageMemberView();
            memberView.Show();
        }

        public void NavigateToTrainingSessions()
        {
            ManageTrainingSessionsView trainingView = new ManageTrainingSessionsView();
            trainingView.ShowDialog();
        }

        public void NavigateToCoachMenu()
        {
            CoachMenuView coachMenuView = new CoachMenuView();
            coachMenuView.Show();
        }

        public void NavigateToParticipations(TrainingSession trainingSession)
        {
            if (trainingSession == null)
            {
                MessageBox.Show("No training session selected.");
                return;
            }

            var participationView = new ParticipationView();
            if (participationView.DataContext is ParticipationViewModel viewModel)
            {
                viewModel.LoadParticipations(trainingSession);
            }
            participationView.ShowDialog();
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
