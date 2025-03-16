using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentationLayer.Services;
using System.Collections.ObjectModel;

namespace MemberPresentationLayer.ViewModel
{
    /// <summary>
    /// ViewModel for listing training sessions.
    /// </summary>
    public partial class ListTrainingSessionViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly TrainingSessionController _trainingSessionController;
        private readonly CoachController _coachController;

        /// <summary>
        /// Collection of training sessions.
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<TrainingSession> trainingSessions;

        /// <summary>
        /// The selected training session.
        /// </summary>
        [ObservableProperty]
        private TrainingSession selectedTrainingSession;

        /// <summary>
        /// Initializes a new instance of the <see cref="ListTrainingSessionViewModel"/> class.
        /// </summary>
        public ListTrainingSessionViewModel()
        {
            _navigationService = new NavigationService();
            _trainingSessionController = new TrainingSessionController();
            _coachController = new CoachController();
            TrainingSessions = new ObservableCollection<TrainingSession>(); // Initialize empty
            LoadTrainingSessions();
        }

        /// <summary>
        /// Loads the training sessions from the controller.
        /// </summary>
        private void LoadTrainingSessions()
        {
            IEnumerable<TrainingSession> trainingSessions = _trainingSessionController.GetAllTrainingSessions();
            foreach (TrainingSession trainingSession in trainingSessions)
            {
                TrainingSessions.Add(trainingSession);
            }
        }

        [RelayCommand]
        private void NavigateToSpecificTrainingSession()
        {
            if (SelectedTrainingSession != null)
            {
                _navigationService.NavigateToSpecificTrainingSession(SelectedTrainingSession);
            }
        }
    }
}
