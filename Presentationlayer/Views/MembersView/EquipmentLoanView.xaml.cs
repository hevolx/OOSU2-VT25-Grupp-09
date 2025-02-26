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
        private readonly DataLoaderService _dataLoaderService;
        private Member member;
        public EquipmentLoanView(Member currentMember)
        {
            InitializeComponent();
            // Instansiera controllers och services
            _equipmentLoanController = new EquipmentLoanController();
            _equipmentController = new EquipmentController();
            _dataLoaderService = new DataLoaderService(null, null, _equipmentLoanController, null, null, null);

            // Ladda in data
            _dataLoaderService.LoadData<EquipmentLoan>(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
            _dataLoaderService.LoadData<Equipment>(_equipmentController.GetAllEquipment, EquipmentComboBox);

            member = currentMember;
        }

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
                };

                _dataLoaderService.AddOrUpdateOrRemove<EquipmentLoan>(equipmentLoan);
                _dataLoaderService.LoadData<EquipmentLoan>(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a start time and an end time");
            }
        }

        private void RemoveEquipmentLoan_Click(object sender, RoutedEventArgs e)
        {
            // Använder pattern matching för att direkt kontrollera om den valda raden i MemberDataGrid
            // är en Member. (Undviker 'as' och använder 'is' istället)
            if (EquipmentLoanDataGrid.SelectedItem is EquipmentLoan selectedEquipmentLoan)
            {
                _dataLoaderService.AddOrUpdateOrRemove<EquipmentLoan>(selectedEquipmentLoan, false, 1);
                _dataLoaderService.LoadData<EquipmentLoan>(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
            }
            else
            {
                MessageBox.Show("Please select an equipment loan to check out.");
            }
        }
    }
}
