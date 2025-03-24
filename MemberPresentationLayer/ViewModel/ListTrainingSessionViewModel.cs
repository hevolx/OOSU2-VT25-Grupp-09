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
    public partial class ListTrainingSessionViewModel : NavigationViewModel
    {
        #region "Controllers"
        private readonly INavigationService _navigationService;
        private readonly TrainingSessionController _trainingSessionController;

        #endregion

        #region "Properties"
        [ObservableProperty]
        private Member currentMember;

        [ObservableProperty]
        private string windowTitle = "TRAINING SESSIONS";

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
        #endregion

        #region "Constructor"
        /// <summary>
        /// Initializes a new instance of the <see cref="ListTrainingSessionViewModel"/> class.
        /// </summary>
        public ListTrainingSessionViewModel()
        {
            _navigationService = new NavigationService();
            _trainingSessionController = new TrainingSessionController();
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
                    trainingSessions = _trainingSessionController.GetAllTrainingSessions();
                    break;

                case "My bookings":
                    trainingSessions = _trainingSessionController.GetTrainingSessionsByMemberId(CurrentMember.MemberId);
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
