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
    public partial class LogInViewModel : ViewModelBase
    {
        private readonly LogInController _logInController;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly MemberController _memberController;
        private readonly IFileDialogService _fileDialogService;

        [ObservableProperty]
        private string userName = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private bool isRegisterMode = false;

        [ObservableProperty]
        private string windowTitle = "Login";

        [ObservableProperty]
        private Member registerMember;

        [ObservableProperty]
        private BitmapImage memberImageSource;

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

        [RelayCommand]
        private void Register()
        {
            if (IsRegisterMode)
            {
                // Implement the logic to save the new member registration
                // For now, just switch back to login mode
                IsRegisterMode = false;
                WindowTitle = "Login";
            }
            else
            {
                IsRegisterMode = true;
                WindowTitle = "Register";
            }
        }

        [RelayCommand]
        private void CancelRegister()
        {
            IsRegisterMode = false;
            WindowTitle = "Login";
            // Clear the textboxes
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
            // Implement the logic to save the new member registration
            // For now, just switch back to login mode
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
            IsRegisterMode = false;
            WindowTitle = "Login";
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
    }
}
