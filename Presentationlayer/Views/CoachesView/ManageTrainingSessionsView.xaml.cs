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

                _dataLoaderService.AddOrUpdateOrRemove<TrainingSession>(trainingSession);

                // Istället för att ladda in data på nytt, anropar vi LoadData metoden i DataLoader klassen
                _dataLoaderService.LoadData<TrainingSession>(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
            }
            else
            {
                MessageBox.Show("Wrong time format, use this time format HH:mm");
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

                _dataLoaderService.AddOrUpdateOrRemove<TrainingSession>(selectedTrainingSession, true);
                _dataLoaderService.LoadData<TrainingSession>(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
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
                _dataLoaderService.AddOrUpdateOrRemove<TrainingSession>(selectedTrainingSession, true, 1);
                _dataLoaderService.LoadData<TrainingSession>(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a training session to remove.");
            }
        }
        private void TrainingSessionsDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (TrainingSessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
            {
                // Create and show the new dialog
                var trainingSessionDialog = new TrainingSessionView(selectedTrainingSession);
                trainingSessionDialog.ShowDialog();
            }
        }
    }
}
