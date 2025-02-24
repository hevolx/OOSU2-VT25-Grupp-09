using Entities;
using System.Windows;

namespace Presentationlayer.Views.CoachesView
{
    /// <summary>
    /// Interaction logic for CoachMenuView.xaml
    /// </summary>
    public partial class CoachMenuView : Window
    {
        private Coach coach;
        public CoachMenuView(Coach currentCoach)
        {
            InitializeComponent();
            coach = currentCoach;
        }

        //Metoder som öppnar nya fönster
        private void ManageEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            ManageEquipmentView equipmentView = new ManageEquipmentView();
            equipmentView.Show();
        }

        private void ManageMembersButton_Click(object sender, RoutedEventArgs e)
        {
            ManageMemberView memberView = new ManageMemberView();
            memberView.Show();
        }

        private void ManageTrainingSessionsButton_Click(object sender, RoutedEventArgs e)
        {
            ManageTrainingSessionsView manageTrainingSessionView = new ManageTrainingSessionsView();
            manageTrainingSessionView.ShowDialog();
        }
    }
}
