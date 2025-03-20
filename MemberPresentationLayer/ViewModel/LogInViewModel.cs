using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Entities.Model.Entities.Model;
using MemberPresentation.Services;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class LogInViewModel : ViewModelBase
    {
        private readonly LogInController _logInController;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;

        [ObservableProperty]
        private string userName = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        public LogInViewModel()
        {
            _logInController = new LogInController();
            _navigationService = new NavigationService();
            _messageService = new MessageService();
        }

        [RelayCommand]
        private void LogIn()
        {
            User authenticatedUser = _logInController.AuthenticateUser(UserName, Password);

            if (authenticatedUser != null && authenticatedUser is Member member)
            {
                // Set the user in SessionManager
                SessionManagerService.Instance.CurrentUser = member;
                _messageService.ShowSuccessMessage($"Logged in successfully as {member.FullName}");

                // Navigera vidare här om nödvändigt
                _navigationService.NavigateToMemberMeny();

            }
            else
            {
                _messageService.ShowErrorMessage("Invalid username or password");
            }

        }

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }
    }
}
