using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Entities.Model.Entities.Model;
using MemberPresentationLayer.View;
using System.Windows;

namespace MemberPresentationLayer.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class LogInViewModel : ObservableObject
    {
        private readonly LogInController _logInController;

        /// <summary>
        /// Gets or sets the title of the window.
        /// </summary>
        [ObservableProperty]
        private string windowTitle;

        /// <summary>
        /// Gets or sets the message to be displayed.
        /// </summary>
        [ObservableProperty]
        private string message;

        /// <summary>
        /// Gets or sets the current user.
        /// </summary>
        [ObservableProperty]
        private User? currentUser;

        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        [ObservableProperty]
        private string userName;

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        [ObservableProperty]
        private string password;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogInViewModel"/> class.
        /// </summary>
        public LogInViewModel()
        {
            _logInController = new LogInController();
            WindowTitle = "Logga in";
        }

        /// <summary>
        /// Command to handle the login process.
        /// </summary>
        [RelayCommand]
        private void Login()
        {
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
            {
                Message = "Vänligen fyll i både användarnamn och lösenord.";
                return;
            }

            CurrentUser = _logInController.AuthenticateUser(UserName, Password);
            if (CurrentUser is Member member)
            {
                Message = $"Välkommen, {member.FullName}!";
                WindowTitle = $"Inloggad som {member.UserName}";

                MemberMenuView memberMenuView = new MemberMenuView(member);
                memberMenuView.Show();
            }
            else
            {
                Message = "Fel användarnamn eller lösenord!";
            }
        }

        /// <summary>
        /// Command to show a message box.
        /// </summary>
        [RelayCommand]
        private void ShowMessage()
        {
            MessageBox.Show("Hej från ViewModel", "MVVM Demo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
