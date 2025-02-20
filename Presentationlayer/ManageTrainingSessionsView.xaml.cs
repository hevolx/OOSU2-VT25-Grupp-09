using Businesslayer;
using Entities;
using System;
using System.Windows;

namespace Presentationlayer
{
    public partial class ManageTrainingSessionsView : Window
    {
        private TrainingSessionController _trainingSessionController;

        public ManageTrainingSessionsView()
        {
            InitializeComponent();
            _trainingSessionController = new TrainingSessionController();
            LoadTrainingSessions();
        }

        // Laddar in träningspass i DataGrid
        private void LoadTrainingSessions()
        {
            DataLoaderService.LoadData<TrainingSession>(_trainingSessionController.GetAllTrainingSessions, TrainingSessionsDataGrid);
        }

        // Skapar en TrainingSession från UI-fälten
        private TrainingSession GetTrainingSessionFromInput()
        {
            var trainingSession = new TrainingSession
            {
                ActivityName = ActivityNameTextBox.Text,
                Location = LocationTextBox.Text
            };

            if (StartDatePicker.SelectedDate.HasValue)
            {
                trainingSession.StartDate = DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value);
            }

            if (TimeOnly.TryParse(StartTimeTextBox.Text, out TimeOnly startTime))
            {
                trainingSession.StartTime = startTime;
            }
            else
            {
                MessageBox.Show("Felaktigt tidsformat! Ange tiden i formatet HH:mm.", "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }

            return trainingSession;
        }

        // Lägger till en träningssession
        private void AddTrainingSession_Click(object sender, RoutedEventArgs e)
        {
            var trainingSession = GetTrainingSessionFromInput();

            if (trainingSession != null)
            {
                _trainingSessionController.AddTrainingSessions(trainingSession);
                MessageBox.Show($"Training session added.");
                LoadTrainingSessions();
            }
        }

        // Uppdaterar en träningssession
        private void UpdateTrainingSession_Click(object sender, RoutedEventArgs e)
        {
            if (TrainingSessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
            {
                var updatedSession = GetTrainingSessionFromInput();

                if (updatedSession != null)
                {
                    // Behåller ID från den markerade träningssessionen
                    updatedSession.TrainingSessionId = selectedTrainingSession.TrainingSessionId;

                    _trainingSessionController.UpdateTrainingSession(updatedSession);
                    MessageBox.Show($"Training session updated.");
                    LoadTrainingSessions();
                }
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
                _trainingSessionController.RemoveTrainingSession(selectedTrainingSession);
                MessageBox.Show($"Training session removed.");
                LoadTrainingSessions();
            }
            else
            {
                MessageBox.Show("Please select a training session to remove.");
            }
        }
    }
}
