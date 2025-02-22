using Businesslayer;
using Entities;
using System.Windows;

namespace Presentationlayer.Views.MembersView
{
    /// <summary>
    /// Interaction logic for EquipmentLoanView.xaml
    /// </summary>
    public partial class EquipmentLoanView : Window
    {
        private readonly EquipmentLoanController _equipmentLoanController;
        private readonly EquipmentController _equipmentController;
        private Member member;
        public EquipmentLoanView(Member currentMember)
        {
            InitializeComponent();
            member = currentMember;
            _equipmentLoanController = new EquipmentLoanController();
            _equipmentController = new EquipmentController();
            DataLoaderService.LoadData<EquipmentLoan>(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
            DataLoaderService.LoadData<Equipment>(_equipmentController.GetAllEquipment, EquipmentComboBox);
        }

        /// <summary>
        /// Lägger till, ta bort eller uppdaterar en medlem i databasen.
        /// Kontrollerar att alla obligatoriska fält är ifyllda innan operationen utförs.
        /// </summary>
        /// <param name="equipmentLoan">Medlemmen som ska läggas till, tas bort eller uppdateras.</param>
        /// <param name="isRemove">Anger om operationen är en borttagning (1) eller inte (0).</param></param>
        #region "Add, update, remove member"
        private void AddOrRemoveEquipmentLoan(EquipmentLoan equipmentLoan, bool isRemove = false)
        {
            if (isRemove == true)
            {
                _equipmentLoanController.RemoveEquipmentLoan(equipmentLoan);
                MessageBox.Show($"Equipment: {equipmentLoan.EquipmentId} has been checked out");
            }
            else
            {
                _equipmentLoanController.AddEquipmentLoan(equipmentLoan);
                MessageBox.Show($"Equipment: {equipmentLoan.EquipmentId} has been checked in");
            }

            // Istället för att ladda in data på nytt, anropar vi LoadData metoden i DataLoader klassen
            DataLoaderService.LoadData<EquipmentLoan>(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
        }
        #endregion
        private void AddEquipmentLoan_Click(object sender, RoutedEventArgs e)
        {
            // Kontrollerar så att den 'nya' medlemmen har iflyllt DateOfBirth
            if (StartTimeDatePicker.SelectedDate.HasValue && EndTimeDatePicker.SelectedDate.HasValue && EquipmentComboBox.SelectedItem is Equipment selectedEquipment)
            {
                EquipmentLoan equipmentLoan = new EquipmentLoan
                {
                    StartTime = StartTimeDatePicker.SelectedDate.Value,
                    EndTime = EndTimeDatePicker.SelectedDate.Value,
                    EquipmentId = selectedEquipment.EquipmentId,
                    MemberId = member.MemberId,
                    Member = member,
                };

                AddOrRemoveEquipmentLoan(equipmentLoan);
            }
            else
            {
                MessageBox.Show("Please select a start time and an end time");
            }
        }

        private void RemoveEquipmentLoan_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
