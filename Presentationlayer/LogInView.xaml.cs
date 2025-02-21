using Businesslayer;
using Entities;
using System.Windows;

namespace Presentationlayer
{
    /// <summary>
    /// Interaction logic for LogInViewxaml.xaml
    /// </summary>
    public partial class LogInView : Window
    {
        private readonly LogInController _logInController;
        public LogInView()
        {
            InitializeComponent();
            _logInController = new LogInController();
        }

        private void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UserNameTextBox.Text;
            string password = PasswordTextBox.Password;

            User user = _logInController.AuthenticateUser(username, password);

            if (user is Coach)
            {
                CoachMenuView coachMenuView = new CoachMenuView(user as Coach);
                coachMenuView.ShowDialog();
            }
            else if (user is Member)
            {
                MemberMenuView memberMenuView = new MemberMenuView(user as Member);
                memberMenuView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Fel användarnamn eller lösenord!", "Inloggning misslyckades", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Not implemented");
        }
    }
}
