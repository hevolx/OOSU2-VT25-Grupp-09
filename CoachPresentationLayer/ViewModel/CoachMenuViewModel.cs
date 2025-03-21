using Businesslayer;
using CoachPresentation.Services;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;

namespace CoachPresentation.ViewModel
{
    public partial class CoachMenuViewModel : ViewModelBase
    {
        #region "Controller and Services"
        // NavigationService används för att navigera mellan sidor.
        private readonly INavigationService _navigationService;

        // MessageService används för att visa meddelanden till användaren.
        private readonly IMessageService _messageService;

        // Coachcontroller används för att hantera logiken för coacher.
        private readonly CoachController _coachController;
        #endregion


        #region "Constructor"
        public CoachMenuViewModel()
        {
            // Hämtar den nuvarande inloggade coachen genom Singleton mönster.
            Coach currentCoach = SessionManager.Instance.CurrentUser as Coach;

            // Services
            _navigationService = new NavigationService();
            _messageService = new MessageService();

            // Controllers
            _coachController = new CoachController();


        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void NavigateToEquipment()
        {
            _navigationService.NavigateToEquipment();
        }
        [RelayCommand]
        private void NavigateToMembers()
        {
            _navigationService.NavigateToMembers();
        }

        [RelayCommand]
        private void NavigateToTrainingSessions()
        {
            _navigationService.NavigateToTrainingSessions();
        }

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }

        [RelayCommand]
        private async Task AddRandomCoachAsync()
        {
            try
            {
                // Await används för att vänta på att metoden ska bli klar innan den går vidare.
                await _coachController.AddRandomCoachFromApiAsync();
                _messageService.AddUser("Random Coach Added!");
            }
            catch (Exception ex)
            {
                // Ifall fel uppstår fångas det här och ett felmeddelande visas.
                _messageService.ShowErrorMessage($"Error: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddRandomMemberAsync()
        {
            try
            {
                await _coachController.AddRandomMemberFromApiAsync();
                _messageService.AddUser("Random Member Added!");
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error: {ex.Message}");
            }
        }
        #endregion
    }
}
