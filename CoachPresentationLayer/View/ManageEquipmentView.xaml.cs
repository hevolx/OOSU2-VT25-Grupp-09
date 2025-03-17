using Businesslayer;
using Entities.Model;
using PresentationLayer.Services;
using System.Windows;

namespace CoachPresentation.View
{
    /// <summary>
    /// Vy för hantering av utrustning
    /// </summary>
    public partial class ManageEquipmentView : Window
    {
        private readonly EquipmentController _equipmentController;
        private readonly DataLoaderService _dataLoaderService;

        // Fördefinierade listor av kategorier och utrustningstillstånd
        public List<string> Categories { get; set; } = new List<string> { "Fotboll", "Handboll", "Ishockey" };
        public List<string> EquipmentCondition { get; set; } = new List<string> { "Ny", "Använd", "Trasig", "Saknad" };
        public List<string> ViewReport { get; set; } = new List<string> { "Alla", "Trasig", "Saknad", "Använd", "Ny" };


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
            _dataLoaderService.LoadData(_equipmentController.GetAllEquipment, EquipmentDataGrid);

            // Sätter ItemSource, dvs. fyller comboboxarna med data.
            FilterReportEquipmentComboBox.ItemsSource = ViewReport;
            CategoryComboBox.ItemsSource = Categories;
            ConditionComboBox.ItemsSource = EquipmentCondition;
        }

        #region "Add equipment"
        private void AddEquipment_Click(object sender, RoutedEventArgs e)
        {
            string equipmentName = EquipmentNameTextBox.Text;
            string category;
            string equipmentCondition;
            int quantity;
            if (string.IsNullOrWhiteSpace(equipmentName))
            {
                MessageBox.Show("Equipment name is required.");
                return;
            }
            if (!string.IsNullOrWhiteSpace(CategoryComboBox.SelectedItem?.ToString()))
            {
                category = CategoryComboBox.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("Category is required.");
                return;
            }
            if (!string.IsNullOrWhiteSpace(ConditionComboBox.SelectedItem?.ToString()))
            {
                equipmentCondition = ConditionComboBox.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("Condition is required.");
                return;
            }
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

            // Om utrustningen redan finns i samma kategori och slitage, uppdatera kvantiteten, annars lägg till ny utrustning
            if (existingEquipment != null)
            {
                existingEquipment.Quantity += quantity;
                _equipmentController.UpdateEquipmentWhenAdding(existingEquipment);
                _dataLoaderService.LoadData(_equipmentController.GetAllEquipment, EquipmentDataGrid);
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
                _dataLoaderService.AddOrUpdateOrRemove(equipment);
                _dataLoaderService.LoadData(_equipmentController.GetAllEquipment, EquipmentDataGrid);
            }
        }
        #endregion

        #region "Update Equipment"
        private void UpdateEquipment_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentDataGrid.SelectedItem is Equipment selectedEquipment)
            {
                if (!string.IsNullOrWhiteSpace(selectedEquipment.EquipmentName))
                {
                    selectedEquipment.EquipmentName = EquipmentNameTextBox.Text;
                }
                else
                {
                    MessageBox.Show("Equipment name is required.");
                    return;
                }
                if (!string.IsNullOrWhiteSpace(CategoryComboBox.SelectedItem?.ToString()))
                {
                    selectedEquipment.Category = CategoryComboBox.SelectedItem.ToString();
                }
                else
                {
                    MessageBox.Show("Category is required.");
                    return;
                }
                if (!string.IsNullOrWhiteSpace(ConditionComboBox.SelectedItem?.ToString()))
                {
                    selectedEquipment.EquipmentCondition = ConditionComboBox.SelectedItem.ToString();
                }
                else
                {
                    MessageBox.Show("Category is required.");
                    return;
                }
                try
                {
                    selectedEquipment.Quantity = int.Parse(QuantityTextBox.Text);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Quantity must be a number");
                    return;
                }
                _dataLoaderService.AddOrUpdateOrRemove(selectedEquipment, true);
                _dataLoaderService.LoadData(_equipmentController.GetAllEquipment, EquipmentDataGrid);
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
                _dataLoaderService.AddOrUpdateOrRemove(selectedEquipment, false, 1);
                _dataLoaderService.LoadData(_equipmentController.GetAllEquipment, EquipmentDataGrid);
            }
            else
            {
                MessageBox.Show("Please select an equipment to remove.");
            }
        }
        #endregion

        #region "View Equipment Report"
        private void FilterReportEquipmentComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            try
            {
                IEnumerable<Equipment> filteredEquipment = null;
                switch (FilterReportEquipmentComboBox.SelectedItem.ToString())
                {
                    case "Alla":
                        filteredEquipment = _equipmentController.GetAllEquipment();
                        break;
                    case "Trasig":
                        filteredEquipment = _equipmentController.GetBrokenEquipment();
                        break;
                    case "Saknad":
                        filteredEquipment = _equipmentController.GetUnavailableEquipment();
                        break;
                    case "Ny":
                        filteredEquipment = _equipmentController.GetNewEquipment();
                        break;
                    case "Använd":
                        filteredEquipment = _equipmentController.GetUsedEquipment();
                        break;
                }
                EquipmentDataGrid.ItemsSource = filteredEquipment;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering data: {ex.Message}");
            }
        }
        #endregion
    }
}
