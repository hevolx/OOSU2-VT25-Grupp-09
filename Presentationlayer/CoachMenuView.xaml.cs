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
    /// Interaction logic for CoachMenuView.xaml
    /// </summary>
    public partial class CoachMenuView : Window
    {
        public CoachMenuView()
        {
            InitializeComponent();
        }

        //Metoder som öppnar nya fönster
        private void ManageEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            EquipmentView equipmentView = new EquipmentView();
            equipmentView.Show();
        }

        private void ManageMembersButton_Click(object sender, RoutedEventArgs e)
        {
            ViewMember memberView = new ViewMember();
            memberView.Show();
        }

        private void ManageTrainingSessionsButton_Click(object sender, RoutedEventArgs e)
        {
            ManageTrainingSessionsView manageTrainingSessionsView = new ManageTrainingSessionsView();
            manageTrainingSessionsView.Show();
        }
    }
}
