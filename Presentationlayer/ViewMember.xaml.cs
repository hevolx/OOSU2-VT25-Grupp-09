using Businesslayer;
using Entities;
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

namespace Presentationlayer
{
    /// <summary>
    /// Interaction logic for ViewMember.xaml
    /// </summary>
    public partial class ViewMember : Window
    {
        private MemberController _memberController;

        /// <summary>
        /// Skapar ett nytt fönster för att visa medlemmar.
        /// Skapar en instans av MemberController och laddar in data
        /// </summary>
        public ViewMember()
        {
            InitializeComponent();
            //var unitOfWork = new UnitOfWork(new SportsystemContext());
            _memberController = new MemberController();
            LoadData();
        }

        /// <summary>
        /// Operation för att ladda in data i datagriden
        /// </summary>
        private void LoadData()
        {
            try
            {
                var members = _memberController.GetAllMembers();
                MemberDataGrid.ItemsSource = members.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fel vid inläsning av data: {ex.Message}");
            }
        }


        /// <summary>
        /// Lägger till en medlem i databasen.
        /// Det som användar skriver in i textfälten sparas i variabler som 
        /// sedan används för att skapa en ny medlem genom _memberController.AddMember(member)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstNameTextBox.Text;
            string lastName = LastNameTextBox.Text;
            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Text;
            DateOnly dateOfBirth = DateOnly.FromDateTime(DateOfBirthDatePicker.SelectedDate.Value);
            string email = EmailTextBox.Text;
            string phoneNumber = PhoneNumberTextBox.Text;

            var member = new Member
            {
                FirstName = firstName,
                LastName = lastName,
                Username = username,
                Password = password,
                DateofBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phoneNumber
            };

            if (member != null)
            {
                _memberController.AddMember(member);
            }
            else
            {
                MessageBox.Show("All inputfields are required");
            }

            LoadData();

            // Tycker att detta inte behövs.
            //FirstNameTextBox.Clear();
            //LastNameTextBox.Clear();
            //UsernameTextBox.Clear();
            //PasswordTextBox.Clear();
            ////DateOfBirthDatePicker.Clear(); går ju inte
            //EmailTextBox.Clear();
            //PhoneNumberTextBox.Clear();

        }

        private void DeleteMember_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void UpdateMember_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
