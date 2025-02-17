using Businesslayer;
using Entities;
using System.Windows;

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
            if (DateOfBirthDatePicker.SelectedDate.HasValue)
            {
                string firstName = FirstNameTextBox.Text;
                string lastName = LastNameTextBox.Text;
                string username = UserNameTextBox.Text;
                string password = PasswordTextBox.Password;
                DateOnly dateOfBirth = DateOnly.FromDateTime(DateOfBirthDatePicker.SelectedDate.Value);
                string email = EmailTextBox.Text;
                string phoneNumber = PhoneNumberTextBox.Text;

                var member = new Member
                {
                    FirstName = firstName,
                    LastName = lastName,
                    UserName = username,
                    Password = password,
                    DateOfBirth = dateOfBirth,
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
            }
            else
            {
                MessageBox.Show("Please select a date of birth");
                return;
            }
            LoadData();
        }

        private void DeleteMember_Click(object sender, RoutedEventArgs e)
        {

        }

        private void UpdateMember_Click(object sender, RoutedEventArgs e)
        {
            // This code row will take the selectedItem and convert it to a Member object,
            // Than it will store it in a local variable called selectedMember
            Member selectedMember = MemberDataGrid.SelectedItem as Member;
            if (selectedMember != null)
            {
                selectedMember.FirstName = FirstNameTextBox.Text;
                selectedMember.LastName = LastNameTextBox.Text;
                selectedMember.UserName = UserNameTextBox.Text;
                selectedMember.Password = PasswordTextBox.Password;
                if (DateOfBirthDatePicker.SelectedDate.HasValue)
                {
                    selectedMember.DateOfBirth = DateOnly.FromDateTime(DateOfBirthDatePicker.SelectedDate.Value);
                }
                selectedMember.Email = EmailTextBox.Text;
                selectedMember.PhoneNumber = PhoneNumberTextBox.Text;

                _memberController.UpdateMember(selectedMember);
                LoadData();
            }
            else
            {
                MessageBox.Show("Please select a member to update.");
            }
        }
    }
}
