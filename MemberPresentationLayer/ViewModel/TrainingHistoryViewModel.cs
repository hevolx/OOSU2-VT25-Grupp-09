using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;

namespace MemberPresentation.ViewModel
{
    public partial class TrainingHistoryViewModel : NavigationViewModel
    {
        #region "Services"
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private ObservableCollection<TrainingSession> _pastTrainingSessions;

        [ObservableProperty]
        private Member _currentMember;
        #endregion


        #region "Constructor"
        public TrainingHistoryViewModel()
        {
            // Service
            _dataLoaderService = new DataLoaderService();

            // Instansiera
            CurrentMember = SessionManagerService.Instance.CurrentUser as Member; // Hämta Singleton-instansen
            PastTrainingSessions = new ObservableCollection<TrainingSession>();

            // Metod
            LoadPastTrainingSessions();
        }
        #endregion

        #region "Helper Methods"
        private void LoadPastTrainingSessions()
        {
            PastTrainingSessions.Clear(); // Rensa befintliga objekt
            IEnumerable<Participation> pastParticipations = _dataLoaderService._participationController.GetPastParticipationsByMemberId(CurrentMember.MemberId);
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
        #endregion

        #region "Commands"
        [RelayCommand]
        private void GoBack()
        {
            _navigationService.NavigateToMemberMeny();
        }
        #endregion
    }
}
