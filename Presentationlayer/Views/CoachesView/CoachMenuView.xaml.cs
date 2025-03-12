using Entities.Model;
using System.Windows;

namespace Presentationlayer.Views.CoachesView
{
    /// <summary>
    /// Vy för coach meny
    /// </summary>
    public partial class CoachMenuView : Window
    {
        private readonly Coach coach;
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
