using Businesslayer;
using CoachPresentation.Services;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using System.Windows.Input;

namespace CoachPresentation.ViewModel
{
    public partial class CoachMenuViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly CoachController _coachController;
        private readonly MemberController _memberController;

        public CoachMenuViewModel()
        {
            Coach currentCoach = SessionManager.Instance.CurrentUser as Coach;
            _navigationService = new NavigationService();
            _messageService = new MessageService();
            _coachController = new CoachController();
            _memberController = new MemberController();

            AddRandomCoachAsyncCommand = new AsyncRelayCommand(AddRandomCoachAsync);
            AddRandomMemberAsyncCommand = new AsyncRelayCommand(AddRandomMemberAsync);
        }

        public ICommand AddRandomCoachAsyncCommand { get; }
        public ICommand AddRandomMemberAsyncCommand { get; }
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

        private async Task AddRandomCoachAsync()
        {
            try
            {
                await _coachController.AddRandomCoachFromApiAsync();
                _messageService.AddUser("Random Coach Added!");
                // Optionally: Add UI feedback, e.g., MessageBox.Show("Random Coach Added!");
            }
            catch (Exception ex)
            {
                // Log the exception or show a message
                _messageService.ShowErrorMessage($"Error: {ex.Message}");
            }
        }

        private async Task AddRandomMemberAsync()
        {
            try
            {
                await _coachController.AddRandomMemberFromApiAsync();
                _messageService.AddUser("Random Member Added!");
                // Optionally: Add UI feedback, e.g., MessageBox.Show("Random Member Added!");
            }
            catch (Exception ex)
            {
                // Log the exception or show a message
                _messageService.ShowErrorMessage($"Error: {ex.Message}");
            }
        }
    }
}
