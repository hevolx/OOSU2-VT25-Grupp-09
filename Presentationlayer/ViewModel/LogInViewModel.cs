using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Entities.Model.Entities.Model;
using Presentationlayer.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentationlayer.ViewModel
{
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

            if (authenticatedUser != null && authenticatedUser is Coach coach)
            {
                // Set the user in SessionManager
                SessionManager.Instance.CurrentUser = coach;
                _messageService.ShowSuccessMessage($"Logged in successfully as {coach.FullName}");

                // Navigera vidare här om nödvändigt
                _navigationService.NavigateToCoachMenu();

            }
            else
            {
                _messageService.ShowErrorMessage("Invalid username or password");
            }
        }
    }
}
