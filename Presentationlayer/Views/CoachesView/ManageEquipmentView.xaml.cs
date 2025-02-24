using Businesslayer;
using Entities;
using System.Windows;

namespace Presentationlayer.Views.CoachesView
{
    /// <summary>
    /// Interaction logic for ViewMember.xaml
    /// </summary>
    public partial class ManageEquipmentView : Window
    {
        private readonly EquipmentController _equipmentController;
        private readonly DataLoaderService _dataLoaderService;

        // Fördefinierade listor av kategorier och utrustningstillstånd
        public List<string> Categories { get; set; } = new List<string> { "Fotboll", "Handboll", "Ishockey" };
        public List<string> EquipmentCondition { get; set; } = new List<string> { "Ny", "Använd", "Trasig", "Saknad" };

        /// <summary>
        /// Skapar ett nytt fönster för att visa equipment.
        /// Skapar en instans av ManageEquipmentView och laddar in data
        /// </summary>
        public ManageEquipmentView()
        {
            InitializeComponent();
            // Instansiera controllers och services"
            _equipmentController = new EquipmentController();
            _dataLoaderService = new DataLoaderService(_equipmentController, null, null, null, null, null);

            // Ladda in data
            _dataLoaderService.LoadData<Equipment>(_equipmentController.GetAllEquipment, EquipmentDataGrid);

            // Sätter ItemSource, dvs. fyller comboboxarna med data.
            CategoryComboBox.ItemsSource = Categories;
            ConditionComboBox.ItemsSource = EquipmentCondition;
        }

        #region "Add equipment"
        private void AddEquipment_Click(object sender, RoutedEventArgs e)
        {
            Categories.ToList();
            EquipmentCondition.ToList();
            string equipmentName = EquipmentNameTextBox.Text;
            string category = CategoryComboBox.SelectedItem.ToString();
            string equipmentCondition = ConditionComboBox.SelectedItem.ToString();
            int quantity;

            try
            {
                quantity = int.Parse(QuantityTextBox.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Quantity must be a number");
                return;
            }
            //kallar på metod och lagrar i "existingEquipment" för att kolla om den redan finns en rad med utrustningen som ska läggas till
            Equipment existingEquipment = _equipmentController.GetEquipmentByNameAndCategory(equipmentName, category, equipmentCondition);

            if (existingEquipment != null)
            {
                existingEquipment.Quantity += quantity;
                _equipmentController.UpdateEquipmentWhenAdding(existingEquipment);
                _dataLoaderService.LoadData<Equipment>(_equipmentController.GetAllEquipment, EquipmentDataGrid);
            }
            else
            {
                Equipment equipment = new Equipment
                {
                    EquipmentName = equipmentName,
                    Category = category,
                    EquipmentCondition = equipmentCondition,
                    Quantity = quantity
                };
                _dataLoaderService.AddOrUpdateOrRemove<Equipment>(equipment);
                _dataLoaderService.LoadData<Equipment>(_equipmentController.GetAllEquipment, EquipmentDataGrid);
            }
        }
        #endregion

        #region "Update Equipment"
        private void UpdateEquipment_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentDataGrid.SelectedItem is Equipment selectedEquipment)
            {
                selectedEquipment.EquipmentName = EquipmentNameTextBox.Text;
                selectedEquipment.Category = CategoryComboBox.SelectedItem.ToString();
                selectedEquipment.EquipmentCondition = ConditionComboBox.SelectedItem.ToString();
                if (int.TryParse(QuantityTextBox.Text, out int quantity))
                {
                    selectedEquipment.Quantity = quantity;
                }
                else
                {
                    MessageBox.Show("Quantity must be a valid number.");
                    return; // Avbryt uppdateringen om konverteringen misslyckas
                }
                _dataLoaderService.AddOrUpdateOrRemove<Equipment>(selectedEquipment, true);
                _dataLoaderService.LoadData<Equipment>(_equipmentController.GetAllEquipment, EquipmentDataGrid);
            }
            else
            {
                MessageBox.Show("Please select an equipment to update.");

            }
        }
        #endregion

        #region "Remove equipment"
        private void RemoveEquipment_Click(object sender, RoutedEventArgs e)
        {
            // Använder pattern matching för att direkt kontrollera om den valda raden i MemberDataGrid
            // är en Member. (Undviker 'as' och använder 'is' istället)
            if (EquipmentDataGrid.SelectedItem is Equipment selectedEquipment)
            {
                _dataLoaderService.AddOrUpdateOrRemove<Equipment>(selectedEquipment, false, 1);
                _dataLoaderService.LoadData<Equipment>(_equipmentController.GetAllEquipment, EquipmentDataGrid);
            }
            else
            {
                MessageBox.Show("Please select an equipment to remove.");
            }
        }
        #endregion

        #region "View Equipment Report"
        private void ViewReportOfUnavailableEquipment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IEnumerable<Equipment> unavailableEquipment = _equipmentController.GetUnavailableEquipment();
                EquipmentDataGrid.ItemsSource = unavailableEquipment;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fel vid filtrering av data: {ex.Message}");
            }
        }
        #endregion
    }
}
