using System;
using System.Collections.Generic;
using System.Linq;
using Businesslayer;
using Entities;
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
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Presentationlayer
{
    /// <summary>
    /// Interaction logic for EquipmentView.xaml
    /// </summary>
    public partial class EquipmentView : Window
    {
        private EquipmentController _equipmentController;

        //Listor för att fylla comboboxar
        public List<string> Categories { get; set; } = new List<string> { "Fotboll", "Handboll", "Ishockey" };
        public List<string> EquipmentCondition { get; set; } = new List<string> { "Ny", "Använd", "Trasig", "Saknad" };

        public EquipmentView()
        {
            InitializeComponent();
            _equipmentController = new EquipmentController();
            DataContext = this; // Sätter EquipmentView som DataContext, vilket gör att bindingar (t.ex. ItemsSource) fungerar
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                var equipment = _equipmentController.GetAllEquipment();
                EquipmentDataGrid.ItemsSource = equipment.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fel vid inläsning av data: {ex.Message}");
            }
        }
        
        private void AddEquipment_Click(object sender, RoutedEventArgs e)
        {
            string equipmentName = EquipmentNameTextBox.Text;
            string category = CategoryComboBox.SelectedItem?.ToString();
            string equipmentCondition = ConditionComboBox.SelectedItem?.ToString();
            int quantity;

            if(!int.TryParse(QuantityTextBox.Text, out quantity))
            {
                MessageBox.Show("Quantity must be a number");
                return;
            }

            //kallar på metod och lagrar i "existingEquipment" för att kolla om den redan finns en rad med utrustningen som ska läggas till
            var existingEquipment = _equipmentController.GetEquipmentByNameAndCategory(equipmentName, category, equipmentCondition);

            if (existingEquipment != null)
            {
                existingEquipment.Quantity += quantity;
                _equipmentController.UpdateEquipmentWhenAdding(existingEquipment);
            }
            else
            {
                var equipment = new Equipment
                {
                    EquipmentName = equipmentName,
                    Category = category,
                    EquipmentCondition = equipmentCondition,
                    Quantity = quantity
                };

                _equipmentController.AddEquipment(equipment);
            }
            

            

            LoadData();
        }
        private void UpdateEquipment_Click(object sender, RoutedEventArgs e)
        {
            Equipment selectedEquipment = EquipmentDataGrid.SelectedItem as Equipment;
            if (selectedEquipment != null)
            {
                selectedEquipment.EquipmentName = EquipmentNameTextBox.Text;
                selectedEquipment.Category = CategoryComboBox.SelectedItem?.ToString();
                selectedEquipment.EquipmentCondition = ConditionComboBox.SelectedItem?.ToString();
                if (int.TryParse(QuantityTextBox.Text, out int quantity))
                {
                    selectedEquipment.Quantity = quantity;
                }
                else
                {
                    MessageBox.Show("Quantity must be a valid number.");
                    return; // Avbryt uppdateringen om konverteringen misslyckas
                }


                _equipmentController.UpdateEquipment(selectedEquipment);
                LoadData();
            }
            else
            {
                MessageBox.Show("Please select a member to update.");
            }
        }

        private void RemoveEquipment_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentDataGrid.SelectedItem is Equipment selectedEquipment)
            {
                _equipmentController.RemoveEquipment(selectedEquipment);
                MessageBox.Show($"Equipment: {selectedEquipment.EquipmentID} has been removed");
                LoadData();

                
            }
            else
            {
                MessageBox.Show("Please select an equipment to remove.");
            }
        }

        private void ViewReportOfUnavailableEquipment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var unavailableEquipment = _equipmentController.GetUnavailableEquipment();
                EquipmentDataGrid.ItemsSource = unavailableEquipment;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fel vid filtrering av data: {ex.Message}");
            }
        }
    }
}
