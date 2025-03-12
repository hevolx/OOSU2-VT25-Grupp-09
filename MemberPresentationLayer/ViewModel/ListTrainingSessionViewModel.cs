using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using System.Collections.ObjectModel;

namespace MemberPresentationLayer.ViewModel
{
    /// <summary>
    /// ViewModel for listing training sessions.
    /// </summary>
    public partial class ListTrainingSessionViewModel : ViewModelBase
    {
        private readonly TrainingSessionController _trainingSessionController;
        private readonly CoachController _coachController;

        /// <summary>
        /// Collection of training sessions.
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<TrainingSession> trainingSessions;

        /// <summary>
        /// Initializes a new instance of the <see cref="ListTrainingSessionViewModel"/> class.
        /// </summary>
        public ListTrainingSessionViewModel()
        {
            _trainingSessionController = new TrainingSessionController();
            _coachController = new CoachController();
            TrainingSessions = new ObservableCollection<TrainingSession>(); // Initialize empty
            LoadTrainingSessions();
        }

        /// <summary>
        /// Loads the training sessions from the controller.
        /// </summary>
        [RelayCommand]
        private void LoadTrainingSessions()
        {
            IEnumerable<TrainingSession> trainingSessions = _trainingSessionController.GetAllTrainingSessions();
            foreach (TrainingSession trainingSession in trainingSessions)
            {
                TrainingSessions.Add(trainingSession);
            }
        }

        [RelayCommand]
        private void DoubleClickTrainingSession()
        {
            throw new NotImplementedException();
        }
        //private void TrainingSessionsDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        //{
        //    if (ListUpcomingTrainingsessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
        //    {
        //        // Create and show the new dialog
        //        ParticipationMemberView participationMemberView = new ParticipationMemberView(selectedTrainingSession);
        //        participationMemberView.ShowDialog();
        //    }
        //}
    }
}
