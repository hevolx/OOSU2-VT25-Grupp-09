using Businesslayer;
using CoachPresentation.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Entities.Model.Entities.Model;

namespace CoachPresentation.ViewModel
{
    public partial class LogInViewModel : ViewModelBase
    {
        #region "Controller and Services"
        // LogInController används för att hantera inloggning.
        private readonly LogInController _logInController;

        // se CoachMenuViewModel för beskrivning av dessa services.
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        #endregion

        #region "Properties"
        /// <summary>
        /// Genererar en property för användarnamn (get; set;), vilket innebär att den både är (read & write).
        /// initialiserad som en tom sträng, för att sedan ersättas av det användaren inmatar.
        /// OnPropertyChanged är en del av ObservableProperty för att uppdatera vyn när värdet ändras.
        /// </summary>
        [ObservableProperty]
        private string userName = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;
        #endregion

        #region "Constructor"
        public LogInViewModel()
        {
            // Controller
            _logInController = new LogInController();

            // Services
            _navigationService = new NavigationService();
            _messageService = new MessageService();
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void LogIn()
        {
            User authenticatedUser = _logInController.AuthenticateUser(UserName, Password);

            if (authenticatedUser != null && authenticatedUser is Coach coach)
            {
                // Spara den inloggade användaren i SessionManager genom Singleton mönster.
                SessionManager.Instance.CurrentUser = coach;
                _messageService.ShowSuccessMessage($"Logged in successfully as {coach.FullName}");

                _navigationService.NavigateToCoachMenu();
            }
            else
            {
                // Om användaren inte är en coach eller inte finns, visa felmeddelande.
                _messageService.ShowErrorMessage("Invalid username or password");
            }
        }
        #endregion
    }
}
