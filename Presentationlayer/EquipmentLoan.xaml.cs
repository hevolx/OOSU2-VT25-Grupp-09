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
    /// Interaction logic for EquipmentLoan.xaml
    /// </summary>
    public partial class EquipmentLoan : Window
    {
        private readonly EquipmentLoanController _equipmentLoanController;
        public EquipmentLoan()
        {
            InitializeComponent();
            _equipmentLoanController = new EquipmentLoanController();
            DataLoaderService.LoadData<EquipmentLoan>(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
        }
        /// <summary>
        /// Lägger till, ta bort eller uppdaterar en medlem i databasen.
        /// Kontrollerar att alla obligatoriska fält är ifyllda innan operationen utförs.
        /// </summary>
        /// <param name="equipmentLoan">Medlemmen som ska läggas till, tas bort eller uppdateras.</param>
        /// <param name="isUpdate">Anger om operationen är en uppdatering (true) eller inte (false).</param>
        /// <param name="isRemove">Anger om operationen är en borttagning (1) eller inte (0).</param></param>
        #region "Add, update, remove member"
        private void AddOrUpdateOrRemoveMember(EquipmentLoan equipmentLoan, bool isUpdate = false, int isRemove = 0)
        {
            if (!string.IsNullOrWhiteSpace(equipmentLoan.) &&
                !string.IsNullOrWhiteSpace(equipmentLoan.LastName) &&
                !string.IsNullOrWhiteSpace(equipmentLoan.UserName) &&
                !string.IsNullOrWhiteSpace(equipmentLoan.Password) &&
                !string.IsNullOrWhiteSpace(equipmentLoan.Email) &&
                !string.IsNullOrWhiteSpace(equipmentLoan.PhoneNumber))
            {
                if (isUpdate == true)
                {
                    _equipmentLoanController.UpdateMember(equipmentLoan);
                    MessageBox.Show($"Member: {equipmentLoan.MemberId} has been updated");
                }
                else if (isUpdate == false && isRemove == 1)
                {
                    _equipmentLoanController.RemoveMember(equipmentLoan);
                    MessageBox.Show($"Member: {equipmentLoan.MemberId} has been removed");
                }
                else
                {
                    _equipmentLoanController.AddMember(equipmentLoan);
                    MessageBox.Show($"Member: {equipmentLoan.MemberId} has been added");
                }

                // Istället för att ladda in data på nytt, anropar vi LoadData metoden i DataLoader klassen
                DataLoaderService.LoadData<EquipmentLoan>(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
            }
            else
            {
                MessageBox.Show("All input fields are required");
                return;
            }
        }
        #endregion
        private void AddEquipmentLoan_Click(object sender, RoutedEventArgs e)
        {
            // Kontrollerar så att den 'nya' medlemmen har iflyllt DateOfBirth
            if (StartTimeDatePicker.SelectedDate.HasValue && EndTimeDatePicker.SelectedDate.HasValue)
            {
                EquipmentLoan equipmentLoan = new EquipmentLoan();
                {
                    FirstName = FirstNameTextBox.Text,
                    LastName = LastNameTextBox.Text,
                    UserName = UserNameTextBox.Text,
                    Password = PasswordTextBox.Password,
                    DateOfBirth = DateOfBirthDatePicker.SelectedDate.Value,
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

        private void RemoveEquipmentLoan_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
