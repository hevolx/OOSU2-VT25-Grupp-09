using Businesslayer;
using Entities.Model;
using PresentationLayer.Services;
using System.Windows;

namespace CoachPresentation.View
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

            _dataLoaderService = new DataLoaderService(null, null, null, _coachController, _trainingSessionController, null);

            _dataLoaderService.LoadData(_coachController.GetAllCoaches, CoachComboBox);
            _dataLoaderService.LoadData(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);

            IntensityComboBox.ItemsSource = Enum.GetValues(typeof(METValue)).Cast<METValue>();

        }

        #region "Add training session"
        // Lägger till en träningssession
        private void AddTrainingSession_Click(object sender, RoutedEventArgs e)
        {
            if (TimeOnly.TryParse(StartTimeTextBox.Text, out TimeOnly startTime) &&
                TimeOnly.TryParse(EndTimeTextBox.Text, out TimeOnly endTime) &&
                CoachComboBox.SelectedItem is Coach selectedCoach &&
                IntensityComboBox.SelectedItem is METValue selectedIntensity)
            {
                TrainingSession trainingSession = new TrainingSession
                {
                    ActivityName = ActivityNameTextBox.Text,
                    Intensity = selectedIntensity,
                    StartDate = DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value),
                    StartTime = startTime, // Konverterad tid
                    EndTime = endTime,
                    Location = LocationTextBox.Text,
                    Description = DescriptionTextBox.Text,
                    CoachId = selectedCoach.CoachId
                };

                _dataLoaderService.AddOrUpdateOrRemove(trainingSession);

                // Istället för att ladda in data på nytt, anropar vi LoadData metoden i DataLoader klassen
                _dataLoaderService.LoadData(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
            }
            else
            {
                MessageBox.Show("Wrong time format, use this time format HH:mm");
            }
        }
        #endregion

        #region "Update training session"
        // Uppdaterar en träningssession
        private void UpdateTrainingSession_Click(object sender, RoutedEventArgs e)
        {
            if (TrainingSessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
            {
                selectedTrainingSession.ActivityName = ActivityNameTextBox.Text;
                if (IntensityComboBox.SelectedItem is TrainingSession selectedIntensity)
                {
                    selectedTrainingSession.Intensity = selectedIntensity.Intensity;
                }
                if (StartDatePicker.SelectedDate.HasValue)
                {
                    selectedTrainingSession.StartDate = DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value);
                }
                selectedTrainingSession.Location = LocationTextBox.Text;
                selectedTrainingSession.Description = DescriptionTextBox.Text;
                if (TimeOnly.TryParse(StartTimeTextBox.Text, out TimeOnly startTime))
                {
                    selectedTrainingSession.StartTime = startTime; // Tilldelar korrekt typ
                }
                if (TimeOnly.TryParse(EndTimeTextBox.Text, out TimeOnly endTime))
                {
                    selectedTrainingSession.EndTime = endTime; // Tilldelar korrekt typ
                }

                _dataLoaderService.AddOrUpdateOrRemove(selectedTrainingSession, true);
                _dataLoaderService.LoadData(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a training session to update.");
            }
        }
        #endregion

        #region "Remove training session"
        // Tar bort en träningssession
        private void RemoveTrainingSession_Click(object sender, RoutedEventArgs e)
        {
            if (TrainingSessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
            {
                _dataLoaderService.AddOrUpdateOrRemove(selectedTrainingSession, true, 1);
                _dataLoaderService.LoadData(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a training session to remove.");
            }
        }
        #endregion

        // Öppnar en ny dialog för att visa deltagare i en träningssession genom att dubeelklcika på en rad
        private void TrainingSessionsDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (TrainingSessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
            {
                // Create and show the new dialog
                var ParticipationView = new ParticipationView(selectedTrainingSession);
                ParticipationView.ShowDialog();
            }
        }
    }
}
