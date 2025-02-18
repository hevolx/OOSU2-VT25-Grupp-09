using Businesslayer;
using Entities;
using System.Windows;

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
            //var unitOfWork = new UnitOfWork(new SportsystemContext());
            _coachController = new CoachController();
            DataLoaderService.LoadData<Coach>(_coachController.GetAllCoaches, CoachDataGrid);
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
                UserName = username,
                Password = password,
                Specialization = specialization
            };

            _coachController.AddCoach(coach);

            DataLoaderService.LoadData<Coach>(_coachController.GetAllCoaches, CoachDataGrid);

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