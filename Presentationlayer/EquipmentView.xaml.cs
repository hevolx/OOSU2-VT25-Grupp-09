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

        public EquipmentView()
        {
            InitializeComponent();
            _equipmentController = new EquipmentController();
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
            string category = CategoryTextBox.Text;
            string equipmentCondition = EquipmentConditionTextBox.Text;
            int quantity;

            if(!int.TryParse(QuantityTextBox.Text, out quantity))
            {
                MessageBox.Show("Quantity must be a number");
                return;
            }

            // Kolla om utrustningen redan finns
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
                selectedEquipment.Category = CategoryTextBox.Text;
                selectedEquipment.EquipmentCondition = EquipmentConditionTextBox.Text;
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
