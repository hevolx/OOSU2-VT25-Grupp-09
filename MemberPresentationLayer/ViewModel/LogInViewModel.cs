using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentationLayer.View;

namespace MemberPresentationLayer.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class LogInViewModel : ObservableObject
    {
        private readonly LogInController _logInController;
        private MemberMenuView? _memberMenuView; // Track the opened window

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

            var user = _logInController.AuthenticateUser(UserName, Password);
            if (user is Member member)
            {
                // Set the user in SessionManager
                SessionManager.Instance.CurrentUser = member;
                Message = $"Välkommen, {member.FullName}!";
                WindowTitle = $"Inloggad som {member.UserName}";

                _memberMenuView = new MemberMenuView();
                _memberMenuView.Show();
            }
            else
            {
                Message = "Fel användarnamn eller lösenord!";
            }
        }
    }
}
