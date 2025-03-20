using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// ViewModel for listing training sessions.
    /// </summary>
    public partial class ListTrainingSessionViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly TrainingSessionController _trainingSessionController;
        private Member currentMember;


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
        /// The selected filter "All training sessions", "My bookings", "Available bookings".
        /// </summary>
        [ObservableProperty]
        private string selectedFilter;

        /// <summary>
        /// Initializes a new instance of the <see cref="ListTrainingSessionViewModel"/> class.
        /// </summary>
        public ListTrainingSessionViewModel()
        {
            _navigationService = new NavigationService();
            _trainingSessionController = new TrainingSessionController();
            TrainingSessions = new ObservableCollection<TrainingSession>(); // Initialize empty
            currentMember = SessionManagerService.Instance.CurrentUser as Member;
            SelectedFilter = "All training sessions";
            //LoadTrainingSessions();
        }

        ///// <summary>
        ///// Loads the training sessions from the controller.
        ///// </summary>
        //private void LoadTrainingSessions()
        //{
        //    IEnumerable<TrainingSession> trainingSessions = _trainingSessionController.GetAllTrainingSessions();
        //    foreach (TrainingSession trainingSession in trainingSessions)
        //    {
        //        TrainingSessions.Add(trainingSession);
        //    }
        //}

        partial void OnSelectedFilterChanged(string value)
        {
            FilterByAvailableOrBookedTrainingSession();
        }

        private void FilterByAvailableOrBookedTrainingSession()
        {
            TrainingSessions.Clear();
            IEnumerable<TrainingSession> trainingSessions = TrainingSessions;

            switch (SelectedFilter)
            {
                case "All training sessions":
                    trainingSessions = _trainingSessionController.GetAllTrainingSessions();
                    break;

                case "My bookings":
                    trainingSessions = _trainingSessionController.GetTrainingSessionsByMemberId(currentMember.MemberId);
                    break;

                case "Available bookings":
                    // Satte denna till max 3 participants för testing purposes. Men jag tänker att 20 participants är mer rimligt.
                    trainingSessions = _trainingSessionController.GetAvailableTrainingSessions(3);
                    break;
            }

            foreach (TrainingSession session in trainingSessions)
            {
                TrainingSessions.Add(session);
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

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }
    }
}
