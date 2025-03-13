using Businesslayer;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentationLayer.Services;

namespace MemberPresentationLayer.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class ParticipationViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;
        private readonly DataLoaderService _dataLoaderService;
        private TrainingSession trainingSession;

        public ParticipationViewModel()
        {
            Member currentMember = SessionManager.Instance.CurrentUser as Member;
            _navigationService = new NavigationService();

            trainingSession = selectedTrainingSession;
            _participationController = new ParticipationController();
            _memberController = new MemberController();

            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, _participationController);

            // Ladda deltagare för den valda träningssessionen
            _dataLoaderService.LoadData(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId, ParticipationDataGrid);
        }

        [RelayCommand]
        private void NavigateToTrainingSession()
        {
            _navigationService.NavigateToTrainingSession();
        }
    }
}
