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
            DataLoaderService.LoadData<Member>(_memberController.GetAllMembers, MemberDataGrid);
        }

        /// <summary>
        /// Lägger till eller uppdaterar en medlem i databasen.
        /// Kontrollerar att alla obligatoriska fält är ifyllda innan operationen utförs.
        /// </summary>
        /// <param name="member">Medlemmen som ska läggas till, tas bort eller uppdateras.</param>
        /// <param name="isUpdate">Anger om operationen är en uppdatering (true) eller inte (false).</param>
        /// <param name="isRemove">Anger om operationen är en borttagning (1) eller inte (0).</param></param>
        private void AddOrUpdateOrRemoveMember(Member member, bool isUpdate = false, int isRemove = 0)
        {
            if (!string.IsNullOrWhiteSpace(member.FirstName) &&
                !string.IsNullOrWhiteSpace(member.LastName) &&
                !string.IsNullOrWhiteSpace(member.UserName) &&
                !string.IsNullOrWhiteSpace(member.Password) &&
                !string.IsNullOrWhiteSpace(member.Email) &&
                !string.IsNullOrWhiteSpace(member.PhoneNumber))
            {
                if (isUpdate == true)
                {
                    _memberController.UpdateMember(member);
                    MessageBox.Show($"Member: {member.MemberId} has been updated");
                }
                else if (isUpdate == false && isRemove == 1)
                {
                    _memberController.RemoveMember(member);
                    MessageBox.Show($"Member: {member.MemberId} has been removed");
                }
                else
                {
                    _memberController.AddMember(member);
                    MessageBox.Show($"Member: {member.MemberId} has been added");
                }

                // Istället för att ladda in data på nytt, anropar vi LoadData metoden i DataLoader klassen
                // Load data
            }
            else
            {
                MessageBox.Show("All input fields are required");
                return;
            }
        }

        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            // Kontrollerar så att den 'nya' medlemmen har iflyllt DateOfBirth
            if (DateOfBirthDatePicker.SelectedDate.HasValue)
            {
                var member = new Member
                {
                    FirstName = FirstNameTextBox.Text,
                    LastName = LastNameTextBox.Text,
                    UserName = UserNameTextBox.Text,
                    Password = PasswordTextBox.Password,
                    DateOfBirth = DateOnly.FromDateTime(DateOfBirthDatePicker.SelectedDate.Value),
                    Email = EmailTextBox.Text,
                    PhoneNumber = PhoneNumberTextBox.Text
                };

                AddOrUpdateOrRemoveMember(member);
            }
            else
            {
                MessageBox.Show("Please select a date of birth");
            }
        }

        private void UpdateMember_Click(object sender, RoutedEventArgs e)
        {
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

                AddOrUpdateOrRemoveMember(selectedMember, true);
            }
            else
            {
                MessageBox.Show("Please select a member to update.");
            }
        }

        private void RemoveMember_Click(object sender, RoutedEventArgs e)
        {
            // Använder pattern matching för att direkt kontrollera om den valda raden i MemberDataGrid
            // är en Member. (Undviker 'as' och använder 'is' istället)
            if (MemberDataGrid.SelectedItem is Member selectedMember)
            {
                // 
                AddOrUpdateOrRemoveMember(selectedMember, false, 1);
            }
            else
            {
                MessageBox.Show("Please select a member to remove.");
            }
        }
    }
}
