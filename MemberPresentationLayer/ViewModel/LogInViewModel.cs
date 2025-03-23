using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Entities.Model.Entities.Model;
using MemberPresentation.Services;
using System.Windows.Media.Imaging;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class LogInViewModel : NavigationViewModel
    {
        #region "Controller"
        private readonly LogInController _logInController;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly MemberController _memberController;
        private readonly IFileDialogService _fileDialogService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string userName = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private bool isRegisterMode = false;

        [ObservableProperty]
        private bool isLoginMode = false;

        [ObservableProperty]
        private bool isWelcomeMode = true;

        [ObservableProperty]
        private string windowTitle = "VOLUME UP YOUR BODY GOALS";

        [ObservableProperty]
        private Member registerMember;

        [ObservableProperty]
        private BitmapImage memberImageSource;
        #endregion

        #region "Constructor"
        public LogInViewModel()
        {
            _logInController = new LogInController();
            _memberController = new MemberController();
            _navigationService = new NavigationService();
            _messageService = new MessageService();
            _fileDialogService = new FileDialogService();
            RegisterMember = new Member
            {
                FirstName = string.Empty,
                LastName = string.Empty,
                UserName = string.Empty,
                Password = string.Empty,
                PhoneNumber = string.Empty,
                Email = string.Empty
            };
        }
        #endregion

        #region "Commands"
        /// <summary>
        /// Log in metod som autentiserar användare mot databasen
        /// </summary>
        [RelayCommand]
        private void LogIn()
        {
            User authenticatedUser = _logInController.AuthenticateUser(UserName, Password);

            if (authenticatedUser != null && authenticatedUser is Member member)
            {
                //Om autentiseringen lyckas sätts den autentiserade medlemmen som den aktuella användaren genom SessionManagerService
                SessionManagerService.Instance.CurrentUser = member;
                _messageService.ShowSuccessMessage($"Logged in successfully as {member.FullName}");

                //När autentisering lyckas så skickas du till nytt fönster genom navigation service
                _navigationService.NavigateToMemberMeny();
            }
            else
            {
                _messageService.ShowErrorMessage("Invalid username or password");
            }
        }

        [RelayCommand]
        private void Register()
        {
            IsRegisterMode = true;
            IsLoginMode = false;
            IsWelcomeMode = false;
            WindowTitle = "REGISTER";
        }

        [RelayCommand]
        private void ShowLogin()
        {
            IsLoginMode = true;
            IsRegisterMode = false;
            IsWelcomeMode = false;
            WindowTitle = "LOGIN";
        }

        [RelayCommand]
        private void BackToWelcome()
        {
            IsWelcomeMode = true;
            IsLoginMode = false;
            IsRegisterMode = false;
            WindowTitle = "VOLUME UP YOUR BODY GOALS";
            ClearFields();
        }

        [RelayCommand]
        private void CancelRegister()
        {
            BackToWelcome();
        }

        private void ClearFields()
        {
            UserName = string.Empty;
            Password = string.Empty;
            RegisterMember = new Member
            {
                FirstName = string.Empty,
                LastName = string.Empty,
                UserName = string.Empty,
                Password = string.Empty,
                PhoneNumber = string.Empty,
                Email = string.Empty
            };
            MemberImageSource = null;
        }

        [RelayCommand]
        private void SaveRegister()
        {
            // Kontrollera om PhoneNumber bara innehåller siffror
            if (string.IsNullOrEmpty(RegisterMember.PhoneNumber) || !RegisterMember.PhoneNumber.All(char.IsDigit))
            {
                _messageService.ShowErrorMessage("Phone number must contain only numbers.");
                return; // Avbryter metoden om valideringen misslyckas
            }

            // Kontrollera om Email innehåller ett "@"-tecken
            if (string.IsNullOrEmpty(RegisterMember.Email) || !RegisterMember.Email.Contains("@"))
            {
                _messageService.ShowErrorMessage("Email must contain an '@' symbol.");
                return; // Avbryter metoden om valideringen misslyckas
            }

            RegisterMember = new Member
            {
                FirstName = RegisterMember.FirstName,
                LastName = RegisterMember.LastName,
                UserName = RegisterMember.UserName,
                Password = RegisterMember.Password,
                PhoneNumber = RegisterMember.PhoneNumber,
                Email = RegisterMember.Email,
                Weight = RegisterMember.Weight,
                UserPicture = RegisterMember.UserPicture
            };

            _memberController.AddMember(RegisterMember);
            _messageService.ShowSuccessMessage("Member registered successfully");

            // After successful registration, go back to welcome screen
            BackToWelcome();
        }

        [RelayCommand]
        private void UploadImage()
        {
            string filePath = _fileDialogService.OpenFileDialog("Image files (*.png;*.jpg)|*.png;*.jpg", "Select a profile picture");

            if (!string.IsNullOrEmpty(filePath))
            {
                RegisterMember.UserPicture = filePath;
                MemberImageSource = new BitmapImage(new Uri(filePath));
            }
        }
        #endregion
    }
}
