using Businesslayer;
using Entities.Model;
using PresentationLayer.Services;
using System.Windows;

namespace CoachPresentation.View
{
    /// <summary>
    /// Interaction logic for ViewMember.xaml
    /// </summary>
    public partial class ManageMemberView : Window
    {
        private readonly MemberController _memberController;
        private readonly DataLoaderService _dataLoaderService;

        /// <summary>
        /// Skapar ett nytt fönster för att visa medlemmar.
        /// Skapar en instans av MemberController och laddar in data
        /// </summary>
        public ManageMemberView()
        {
            InitializeComponent();
            _memberController = new MemberController();
            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, null);
            _dataLoaderService.LoadData(_memberController.GetAllMembers, MemberDataGrid);
        }
        #region "Add member"
        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            // Kontrollerar så att den 'nya' medlemmen har iflyllt DateOfBirth
            if (DateOfBirthDatePicker.SelectedDate.HasValue)
            {
                Member member = new Member
                {
                    FirstName = FirstNameTextBox.Text,
                    LastName = LastNameTextBox.Text,
                    UserName = UserNameTextBox.Text,
                    Password = PasswordTextBox.Password,
                    DateOfBirth = DateOfBirthDatePicker.SelectedDate.Value,
                    Email = EmailTextBox.Text,
                    PhoneNumber = PhoneNumberTextBox.Text,
                    PaymentStatus = PaymentStatusCheckBox.IsChecked ?? false, // Fix for CS8629
                    Weight = double.Parse(WeightTextBox.Text)
                };

                _dataLoaderService.AddOrUpdateOrRemove(member);
                _dataLoaderService.LoadData(_memberController.GetAllMembers, MemberDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a date of birth");
            }
        }
        #endregion

        #region "Update member"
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
                    selectedMember.DateOfBirth = DateOfBirthDatePicker.SelectedDate.Value;
                }
                selectedMember.Email = EmailTextBox.Text;
                selectedMember.PhoneNumber = PhoneNumberTextBox.Text;
                selectedMember.PaymentStatus = PaymentStatusCheckBox.IsChecked ?? false;
                selectedMember.Weight = double.Parse(WeightTextBox.Text);

                _dataLoaderService.AddOrUpdateOrRemove(selectedMember, true);
                _dataLoaderService.LoadData(_memberController.GetAllMembers, MemberDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a member to update.");
            }
        }
        #endregion

        #region "Remove member"
        private void RemoveMember_Click(object sender, RoutedEventArgs e)
        {
            // Använder pattern matching för att direkt kontrollera om den valda raden i MemberDataGrid
            // är en Member. (Undviker 'as' och använder 'is' istället)
            if (MemberDataGrid.SelectedItem is Member selectedMember)
            {
                _dataLoaderService.AddOrUpdateOrRemove(selectedMember, false, 1);
                _dataLoaderService.LoadData(_memberController.GetAllMembers, MemberDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a member to remove.");
            }
        }
        #endregion

        #region "Active members"
        //Metod för att visa alla aktiva medlemmar
        private void ActiveMembers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IEnumerable<Member> activeMembers = _memberController.GetActiveMembers();
                MemberDataGrid.ItemsSource = activeMembers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fel vid filtrering av data: {ex.Message}");
            }
        }
        #endregion

        //private void MemberDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        //{

        //}
    }
}
