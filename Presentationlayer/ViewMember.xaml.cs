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
        /// Användare skriver in i textfälten som lagras i lokala variabler som 
        /// sedan används för att skapa en ny instans av medlem genom _memberController.AddMember(member)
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

                // Kontrollerar att alla fält är ifyllda genom att kolla så att de 'inte' är tomma eller null
                if (!string.IsNullOrWhiteSpace(member.FirstName) &&
                    !string.IsNullOrWhiteSpace(member.LastName) &&
                    !string.IsNullOrWhiteSpace(member.UserName) &&
                    !string.IsNullOrWhiteSpace(member.Password) &&
                    !string.IsNullOrWhiteSpace(member.Email) &&
                    !string.IsNullOrWhiteSpace(member.PhoneNumber))
                {
                    _memberController.AddMember(member);
                    MessageBox.Show($"Member: {member.MemberId} has been added");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("All input fields are required");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please select a date of birth");
                return;
            }
        }


        /// <summary>
        /// Uppdaterar vald medlem med ny information från textfältenw
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateMember_Click(object sender, RoutedEventArgs e)
        {
            // Denna kodrad tar selectedItem och konverterar till ett Member-objekt,
            // därefter lagras det i en lokal variabel kallad selectedMember.   
            if (MemberDataGrid.SelectedItem is Member selectedMember)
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

                if (!string.IsNullOrWhiteSpace(selectedMember.FirstName) &&
                    !string.IsNullOrWhiteSpace(selectedMember.LastName) &&
                    !string.IsNullOrWhiteSpace(selectedMember.UserName) &&
                    !string.IsNullOrWhiteSpace(selectedMember.Password) &&
                    !string.IsNullOrWhiteSpace(selectedMember.Email) &&
                    !string.IsNullOrWhiteSpace(selectedMember.PhoneNumber))
                {
                    _memberController.UpdateMember(selectedMember);
                    MessageBox.Show($"Member: {selectedMember.MemberId} has been updated");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("All input fields are required");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please select a member to update.");
                return;
            }
        }

        private void RemoveMember_Click(object sender, RoutedEventArgs e)
        {
            // Använder pattern matching för att direkt kontrollera om den valda raden i MemberDataGrid
            // är en Member. (Undviker 'as' och använder 'is' istället)
            if (MemberDataGrid.SelectedItem is Member selectedMember)
            {
                _memberController.RemoveMember(selectedMember);
                MessageBox.Show($"Member: {selectedMember.MemberId} has been removed");
                LoadData();
            }
            else
            {
                MessageBox.Show("Please select a member to remove.");
            }
        }
    }
}
