using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;

namespace MemberPresentation.ViewModel
{
    public partial class TrainingHistoryViewModel : ViewModelBase
    {
        private readonly ParticipationController _participationController;
        private readonly SessionManagerService _sessionManager;
        private readonly INavigationService _navigationService;
        private bool _isClosing;

        [ObservableProperty]
        private ObservableCollection<TrainingSession> _pastTrainingSessions;

        [ObservableProperty]
        private Member _currentMember;

        public TrainingHistoryViewModel()
        {
            _participationController = new ParticipationController();
            CurrentMember = SessionManagerService.Instance.CurrentUser as Member; // Hämta Singleton-instansen
            _pastTrainingSessions = new ObservableCollection<TrainingSession>();
            _navigationService = new NavigationService();
            LoadPastTrainingSessions();
        }

        private void LoadPastTrainingSessions()
        {
            PastTrainingSessions.Clear(); // Rensa befintliga objekt
            IEnumerable<Participation> pastParticipations = _participationController.GetPastParticipationsByMemberId(CurrentMember.MemberId);
            foreach (Participation participation in pastParticipations)
            {
                if (participation.TrainingSession != null)
                {
                    PastTrainingSessions.Add(participation.TrainingSession); // Lägg till ett i taget
                }
                else
                {
                    return;
                }
            }
        }

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }
    }
}
