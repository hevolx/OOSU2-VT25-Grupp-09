using Businesslayer;
using Entities.Model;
using PresentationLayer.Services;
using System.Windows;

namespace CoachPresentation.View.MembersView
{
    /// <summary>
    /// Interaction logic for EquipmentLoanView.xaml
    /// </summary>
    public partial class EquipmentLoanView : Window
    {
        private readonly EquipmentLoanController _equipmentLoanController;
        private readonly EquipmentController _equipmentController;
        private readonly DataLoaderService _dataLoaderService;
        //Lagrar den inloggade medlemmen som ska låna utrustningen
        private Member member;
        public EquipmentLoanView(Member currentMember)
        {
            InitializeComponent();
            // Instansiera controllers och services
            _equipmentLoanController = new EquipmentLoanController();
            _equipmentController = new EquipmentController();
            _dataLoaderService = new DataLoaderService(null, null, _equipmentLoanController, null, null, null);

            // Ladda in data
            _dataLoaderService.LoadData(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
            _dataLoaderService.LoadData(_equipmentController.GetAllEquipment, EquipmentComboBox);

            member = currentMember;
        }
        #region "Add equipment loan"
        private void AddEquipmentLoan_Click(object sender, RoutedEventArgs e)
        {
            //Kontrollerar att start- och sluttid är valda och att en utrustning är vald
            //Skapar ett nytt lån med data från UI
            if (StartTimeDatePicker.SelectedDate.HasValue && EndTimeDatePicker.SelectedDate.HasValue && EquipmentComboBox.SelectedItem is Equipment selectedEquipment)
            {
                EquipmentLoan equipmentLoan = new EquipmentLoan
                {
                    StartTime = StartTimeDatePicker.SelectedDate.Value,
                    EndTime = EndTimeDatePicker.SelectedDate.Value,
                    EquipmentId = selectedEquipment.EquipmentId,
                    MemberId = member.MemberId,
                };

                _dataLoaderService.AddOrUpdateOrRemove(equipmentLoan);
                _dataLoaderService.LoadData(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a start time and an end time");
            }
        }
        #endregion

        #region "Remove equipment loan"
        private void RemoveEquipmentLoan_Click(object sender, RoutedEventArgs e)
        {

            if (EquipmentLoanDataGrid.SelectedItem is EquipmentLoan selectedEquipmentLoan)
            {
                _dataLoaderService.AddOrUpdateOrRemove(selectedEquipmentLoan, false, 1);
                _dataLoaderService.LoadData(_equipmentLoanController.GetAllEquipmentLoan, EquipmentLoanDataGrid);
            }
            else
            {
                MessageBox.Show("Please select an equipment loan to check out.");
            }
        }
        #endregion
    }
}
