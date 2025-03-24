using CoachPresentation.Services;
using CommunityToolkit.Mvvm.Input;

namespace CoachPresentation.ViewModel
{
    public partial class CoachMenuViewModel : NavigationViewModel
    {
        #region "Services"
        // MessageService används för att visa meddelanden till användaren.
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        #endregion


        #region "Constructor"
        public CoachMenuViewModel()
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void NavigateToEquipmentView()
        {
            _navigationService.NavigateToEquipment();
        }
        [RelayCommand]
        private void NavigateToMembersView()
        {
            _navigationService.NavigateToMembers();
        }

        [RelayCommand]
        private void NavigateToTrainingSessions()
        {
            _navigationService.NavigateToTrainingSessions();
        }

        [RelayCommand]
        private void LogOutView()
        {
            _navigationService.LogOut();
        }

        [RelayCommand]
        private async Task AddRandomCoachAsync()
        {
            try
            {
                // Await används för att vänta på att metoden ska bli klar innan den går vidare.
                await _dataLoaderService._coachController.AddRandomCoachFromApiAsync();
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
                await _dataLoaderService._coachController.AddRandomMemberFromApiAsync();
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
