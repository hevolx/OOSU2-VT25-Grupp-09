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
    public partial class ListTrainingSessionViewModel : NavigationViewModel
    {
        #region "Services"
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private Member _currentMember;

        [ObservableProperty]
        private string _windowTitle = "TRAINING SESSIONS";

        /// <summary>
        /// Collection of training sessions.
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<TrainingSession> _trainingSessions;

        /// <summary>
        /// The selected training session.
        /// </summary>
        [ObservableProperty]
        private TrainingSession _selectedTrainingSession;

        /// <summary>
        /// The selected filter "All training sessions", "My bookings", "Available bookings".
        /// </summary>
        [ObservableProperty]
        private string _selectedFilter;
        #endregion

        #region "Constructor"
        /// <summary>
        /// Initializes a new instance of the <see cref="ListTrainingSessionViewModel"/> class.
        /// </summary>
        public ListTrainingSessionViewModel()
        {
            // Service
            _dataLoaderService = new DataLoaderService();

            // Initialiera
            TrainingSessions = new ObservableCollection<TrainingSession>();
            CurrentMember = SessionManagerService.Instance.CurrentUser as Member;
            SelectedFilter = "All training sessions";
        }
        #endregion

        #region "Helper methods"
        partial void OnSelectedFilterChanged(string value)
        {
            FilterByAvailableOrBookedTrainingSession();
        }

        /// <summary>
        /// Denna metod används för comboboxen för att filtrera mellan alla, mina och bookningsbara träningssessioner
        /// </summary>
        private void FilterByAvailableOrBookedTrainingSession()
        {
            TrainingSessions.Clear();
            //Deklarerar en lokal variabel för att temporärt hålla de filtrerade träningspassen
            //Man kan säga att "trainingSessions kommer att innehålla olika uppsättningar av Trainingsession-objekt beroende på switch satsen
            IEnumerable<TrainingSession> trainingSessions = TrainingSessions;

            switch (SelectedFilter)
            {
                case "All training sessions":
                    trainingSessions = _dataLoaderService._trainingSessionController.GetAllTrainingSessions();
                    break;

                case "My bookings":
                    trainingSessions = _dataLoaderService._trainingSessionController.GetTrainingSessionsByMemberId(CurrentMember.MemberId);
                    break;

                case "Available bookings":
                    // Satte denna till max 3 participants för testing purposes. Men jag tänker att 20 participants är mer rimligt.
                    trainingSessions = _dataLoaderService._trainingSessionController.GetAvailableTrainingSessions(3);
                    break;
            }
            foreach (TrainingSession session in trainingSessions)
            {
                TrainingSessions.Add(session);
            }
        }
        #endregion

        #region "Commands"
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
            _navigationService.NavigateToMemberMeny();
        }
        #endregion
    }
}
