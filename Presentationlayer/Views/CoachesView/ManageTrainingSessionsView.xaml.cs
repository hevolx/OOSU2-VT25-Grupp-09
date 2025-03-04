using Businesslayer;
using Entities;
using System.Windows;

namespace Presentationlayer.Views.CoachesView
{
    public partial class ManageTrainingSessionsView : Window
    {
        private DataLoaderService _dataLoaderService;
        private TrainingSessionController _trainingSessionController;
        private CoachController _coachController;

        public ManageTrainingSessionsView()
        {
            InitializeComponent();
            _trainingSessionController = new TrainingSessionController();
            _coachController = new CoachController();

            _dataLoaderService = new DataLoaderService(null, null, null, _coachController, _trainingSessionController);

            _dataLoaderService.LoadData<Coach>(_coachController.GetAllCoaches, CoachComboBox);
            _dataLoaderService.LoadData<TrainingSession>(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
        }


        private void AddOrUpdateOrRemoveTrainingSession(TrainingSession trainingSession, bool isUpdate = false, int isRemove = 0)
        {
            if (!string.IsNullOrWhiteSpace(trainingSession.ActivityName) &&
                !string.IsNullOrWhiteSpace(trainingSession.Location))
            {
                if (isUpdate == true)
                {
                    _trainingSessionController.UpdateTrainingSession(trainingSession);
                    MessageBox.Show($"Training Session: {trainingSession.TrainingSessionId} has been updated");
                }
                else if (isUpdate == false && isRemove == 1)
                {
                    _trainingSessionController.RemoveTrainingSession(trainingSession);
                    MessageBox.Show($"Training Session: {trainingSession.TrainingSessionId} has been removed");
                }
                else
                {
                    _trainingSessionController.AddTrainingSessions(trainingSession);
                    MessageBox.Show($"Training Session: {trainingSession.TrainingSessionId} has been added");
                }

                // Istället för att ladda in data på nytt, anropar vi LoadData metoden i DataLoader klassen
                _dataLoaderService.LoadData<TrainingSession>(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
            }
            else
            {
                MessageBox.Show("All input fields are required");
                return;
            }
        }






        // Lägger till en träningssession
        private void AddTrainingSession_Click(object sender, RoutedEventArgs e)
        {
            if (TimeOnly.TryParse(StartTimeTextBox.Text, out TimeOnly startTime) &&
                CoachComboBox.SelectedItem is Coach selectedCoach)
            {
                TrainingSession trainingSession = new TrainingSession
                {
                    ActivityName = ActivityNameTextBox.Text,
                    StartDate = DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value),
                    StartTime = startTime, // Konverterad tid
                    Location = LocationTextBox.Text,
                    CoachId = selectedCoach.CoachId
                };

                AddOrUpdateOrRemoveTrainingSession(trainingSession);
            }
            else
            {
                MessageBox.Show("Felaktigt format på starttid. Ange tiden i formatet HH:mm.");
            }
        }


        // Uppdaterar en träningssession
        private void UpdateTrainingSession_Click(object sender, RoutedEventArgs e)
        {
            if (TrainingSessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
            {
                selectedTrainingSession.ActivityName = ActivityNameTextBox.Text;
                if (StartDatePicker.SelectedDate.HasValue)
                {
                    selectedTrainingSession.StartDate = DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value);
                }
                selectedTrainingSession.Location = LocationTextBox.Text;
                if (TimeOnly.TryParse(StartTimeTextBox.Text, out TimeOnly startTime))
                {
                    selectedTrainingSession.StartTime = startTime; // Tilldelar korrekt typ
                }

                AddOrUpdateOrRemoveTrainingSession(selectedTrainingSession, true);
            }
            else
            {
                MessageBox.Show("Please select a training session to update.");
            }
        }

        // Tar bort en träningssession
        private void RemoveTrainingSession_Click(object sender, RoutedEventArgs e)
        {
            if (TrainingSessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
            {
                AddOrUpdateOrRemoveTrainingSession(selectedTrainingSession, false, 1);
            }
            else
            {
                MessageBox.Show("Please select a training session to remove.");
            }
        }
    }
}
