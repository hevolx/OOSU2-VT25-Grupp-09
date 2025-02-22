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
            EquipmentView equipmentView = new EquipmentView();
            equipmentView.Show();
        }

        private void ManageMembersButton_Click(object sender, RoutedEventArgs e)
        {
            MemberView memberView = new MemberView(coach);
            memberView.Show();
        }

        private void ManageTrainingSessionsButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
