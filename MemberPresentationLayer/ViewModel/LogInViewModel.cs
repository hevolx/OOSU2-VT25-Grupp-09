using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Entities.Model.Entities.Model;
using MemberPresentationLayer.Services;
using System.Windows;


namespace MemberPresentationLayer.ViewModel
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

        public LogInViewModel()
        {
            _logInController = new LogInController();
            _navigationService = new NavigationService();
        }

        [ObservableProperty]
        private string userName = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [RelayCommand]
        private void LogIn()
        {
            User authenticatedUser = _logInController.AuthenticateUser(UserName, Password);

            if (authenticatedUser != null && authenticatedUser is Member member)
            {
                // Set the user in SessionManager
                SessionManager.Instance.CurrentUser = member;
                MessageBox.Show($"Logged in successfully as {member.Email}");
                // Navigera vidare här om nödvändigt
                _navigationService.NavigateToMemberMeny((Member)authenticatedUser);

            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
        }
    }
}
