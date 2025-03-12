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
        private MemberMenuView? _memberMenuView; // Track the opened window
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;

        //public ICommand LoginCommand { get; }

        public LogInViewModel()
        {
            _logInController = new LogInController();
            _navigationService = new NavigationService();
            _messageService = new MessageService();
            //LoginCommand = new Commands.RelayCommand(LogIn);
        }

        //ObservableProperty används för att notifiera vyn om att en property har ändrats
        [ObservableProperty]
        private string userName = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private bool isLoggedIn;

        //Istället för att manuellt implementera relaycommand så använder vi oss av CommunityToolkit.Mvvm.Input
        [RelayCommand]
        private void LogIn()
        {
            User authenticatedUser = _logInController.AuthenticateUser(UserName, Password);

            //Istället för att använda MessageBox direkt så använder vi oss av IMessageService
            //Istället för att öppna ett nytt fönster direkt så använder vi oss av INavigationService
            //Detta för att separera presentation från logik
            if (authenticatedUser != null && authenticatedUser is Member member)
            {

                IsLoggedIn = true;
                _messageService.ShowSuccessMessage($"Logged in successfully as {member.FullName}");
                SessionManager.Instance.CurrentUser = member;
                // Navigera vidare här
                _navigationService.NavigateToMemberMeny();
                
            }
            else
            {
                IsLoggedIn = false;
                _messageService.ShowErrorMessage("Invalid username or password. Please try again.");
            }
            
        }
    }
}
