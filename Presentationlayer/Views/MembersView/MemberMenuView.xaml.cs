using Entities.Model;
using System.Windows;

namespace Presentationlayer.Views.MembersView
{
    /// <summary>
    /// Vy för medlemsmeny
    /// </summary>
    public partial class MemberMenuView : Window
    {
        private Member member;
        public MemberMenuView(Member currentMember)
        {
            InitializeComponent();
            member = currentMember;
        }
        //Metoder som öppnar nya fönster
        private void UpcommingTrainingSessionButton_Click(object sender, RoutedEventArgs e)
        {
            ListUpcomingTrainingsessionsView listUpcomingTrainingsessionsView = new ListUpcomingTrainingsessionsView();
            listUpcomingTrainingsessionsView.ShowDialog();
        }

        private void LoanEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            EquipmentLoanView equipmentLoanView = new EquipmentLoanView(member);
            equipmentLoanView.ShowDialog();
        }
    }
}
