using Entities.Model;
using MemberPresentation.ViewModel;
using WebGUI.Services;

namespace MemberPresentation.Services
{
    /// <summary>
    /// Webbversion av MemberPresentationLayer/Services/NavigationService.cs.
    /// I stället för att öppna ett nytt WPF-fönster navigeras till motsvarande sida.
    /// </summary>
    public class NavigationService : INavigationService
    {
        public void NavigateToMemberMeny()
        {
            WebNavigation.Go("member/menu");
        }

        public void NavigateToTrainingSession()
        {
            WebNavigation.Go("member/trainingsessions");
        }

        public void NavigateToEquipmentLoan()
        {
            WebNavigation.Go("member/equipmentloan");
        }

        public void NavigateToMemberProfile()
        {
            WebNavigation.Go("member/profile");
        }

        public void NavigateToSpecificTrainingSession(TrainingSession trainingSession)
        {
            ParticipationViewModel.CurrentTrainingSession = trainingSession;
            WebNavigation.Go("member/participation");
        }

        public void NavigateToViewMembers()
        {
            WebNavigation.Go("member/members");
        }

        public void LogOut()
        {
            SessionManagerService.Instance.CurrentUser = null;
            WebNavigation.Go("member");
        }
    }
}
