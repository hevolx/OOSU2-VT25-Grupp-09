using Datalayer;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Businesslayer;
using Entities;

namespace Presentationlayer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private CoachController _coachController;

        public MainWindow()
        {
            InitializeComponent();
            var unitOfWork = new UnitOfWork(new SportsystemContext());
            _coachController = new CoachController(unitOfWork);
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var coaches = _coachController.GetAllCoaches();
                CoachDataGrid.ItemsSource = coaches.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fel vid inläsning av data: {ex.Message}");
            }
        }


        private void AddCoach_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstNameTextBox.Text;
            string lastName = LastNameTextBox.Text;
            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Text;
            string specialization = SpecializationTextBox.Text;

            var coach = new Coach
            {
                FirstName = firstName,
                LastName = lastName,
                Username = username,
                Password = password,
                Specialization = specialization
            };

            _coachController.AddCoach(coach);

            LoadData();

            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            UsernameTextBox.Clear();
            PasswordTextBox.Clear();
            SpecializationTextBox.Clear();

        }

        private void DeleteCoach_Click(object sender, RoutedEventArgs e)
        {

        }

        private void UpdateCoach_Click(object sender, RoutedEventArgs e)
        {

        }

        private void LoadCoach_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}