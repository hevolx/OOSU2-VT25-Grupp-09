using Businesslayer;
using Entities.Model;
using Entities.Model.Entities.Model;
using Presentationlayer.Views.CoachesView;
using Presentationlayer.Views.MembersView;
using System.Windows;

namespace Presentationlayer.Views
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

        //Metod som kör när logga in knappen trycks.
        //Kollar om användarnamn och lösenord stämmer genom att kalla på AuthenticateUser()
        //och öppnar rätt fönster beroende på om det är en coach eller medlem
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

        private void UserNameTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}
