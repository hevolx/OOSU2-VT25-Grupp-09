using MemberPresentationLayer.View;

namespace MemberPresentationLayer.Services
{
    public class NavigationService : INavigationService
    {
        public void NavigateToMemberMeny()
        {
            MemberMenuView memberMenuView = new MemberMenuView();
            memberMenuView.ShowDialog();
        }
        public void NavigateToTrainingSession()
        {
            ListTrainingSessionView listTrainingSessionView = new ListTrainingSessionView();
            listTrainingSessionView.ShowDialog();
        }
    }
}
