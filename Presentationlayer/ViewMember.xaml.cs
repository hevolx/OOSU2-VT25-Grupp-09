using Businesslayer;
using Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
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

        public ViewMember()
        {
            InitializeComponent();
            //var unitOfWork = new UnitOfWork(new SportsystemContext());
            _memberController = new MemberController();

            const int snugContentWidth = 875;
            const int snugContentHeight = 450;

            var horizontalBorderHeight = SystemParameters.ResizeFrameHorizontalBorderHeight;
            var verticalBorderWidth = SystemParameters.ResizeFrameVerticalBorderWidth;
            var captionHeight = SystemParameters.CaptionHeight;

            Width = snugContentWidth + 2 * verticalBorderWidth;
            Height = snugContentHeight + captionHeight + 2 * horizontalBorderHeight;
            LoadData();
        }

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



        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstNameTextBox.Text;
            string lastName = LastNameTextBox.Text;
            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Text;
            DateOnly dateOfBirth = DateOnly.FromDateTime(DateOfBirthDatePicker.SelectedDate.Value);
            string email = EmailTextBox.Text;
            string phoneNumber = PhoneNumberTextBox.Text;
            

            // Validate phone number
            if (!(phoneNumber.Length == 10 && long.TryParse(phoneNumber, out _)))
            {
                MessageBox.Show("Phone number must be a valid 10-digit number.");
                return; // Exit the method if phone number is invalid
            }

            // Validate email
            if (!email.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address containing '@'.");
                return; // Exit the method if email is invalid
            }

            // Create member if both phone number and email are valid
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

            _memberController.AddMember(member);

            // Reload data after adding member
            LoadData();

            // Clear form fields
            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            UsernameTextBox.Clear();
            PasswordTextBox.Clear();
            // DateOfBirthDatePicker.Clear(); // This doesn't work, but you can reset the date picker programmatically if needed
            EmailTextBox.Clear();
            PhoneNumberTextBox.Clear();
        }

        private void DeleteMember_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void UpdateMember_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
