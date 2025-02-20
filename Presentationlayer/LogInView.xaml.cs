using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Businesslayer;
using Entities;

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

            var user = _logInController.AuthenticateUser(username, password);

            if (user == null)
            {
                MessageBox.Show("Fel användarnamn eller lösenord!", "Inloggning misslyckades", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (user is Coach)
            {
                CoachMenuView coachMenuView = new CoachMenuView();
                coachMenuView.Show();
            }

            else if(user is Member)
            {
                MemberMenuView memberMenuView = new MemberMenuView();
                memberMenuView.Show();
            }
            
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Not implemented");
        }
    }
}
