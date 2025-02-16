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
                _equipmentController.UpdateEquipment(existingEquipment);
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

        private void DeleteEquipment_Click(object sender, RoutedEventArgs e)
        {

        }

        private void UpdateEquipment_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
