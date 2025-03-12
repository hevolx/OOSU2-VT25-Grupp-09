using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentationLayer.Services;
using MemberPresentationLayer.View;


namespace MemberPresentationLayer.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class LogInViewModel: ViewModelBase
    {
        private readonly LogInController _logInController;
        private readonly INavigationService _navigationService;

        public ICommand LoginCommand { get; }

        public LogInViewModel()
        {
            _logInController = new LogInController();
            _navigationService = new NavigationService();
            LoginCommand = new Commands.RelayCommand(LogIn);
        }

        [ObservableProperty]
        private string userName = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        private void LogIn(object parameter)
        {
            User authenticatedUser = _logInController.AuthenticateUser(UserName, Password);

            if (authenticatedUser != null && authenticatedUser is Member)
            {
                MessageBox.Show($"Logged in successfully as {authenticatedUser.UserName}");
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
