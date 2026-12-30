using CoachPresentation.ViewModel;
using Entities.Model;
using WebGUI.Services;

namespace CoachPresentation.Services
{
    /// <summary>
    /// Webbversion av CoachPresentationLayer/Services/NavigationService.cs.
    /// I stället för att öppna ett nytt WPF-fönster navigeras till motsvarande sida.
    /// </summary>
    public class NavigationService : INavigationService
    {
        public void NavigateToEquipment()
        {
            WebNavigation.Go("coach/equipment");
        }

        public void NavigateToMembers()
        {
            WebNavigation.Go("coach/members");
        }

        public void NavigateToTrainingSessions()
        {
            WebNavigation.Go("coach/trainingsessions");
        }

        public void NavigateToCoachMenu()
        {
            WebNavigation.Go("coach/menu");
        }

        public void NavigateToParticipations(TrainingSession trainingSession)
        {
            ParticipationViewModel.CurrentTrainingSession = trainingSession;
            WebNavigation.Go("coach/participation");
        }

        public void LogOut()
        {
            SessionManager.Instance.CurrentUser = null;
            WebNavigation.Go("coach");
        }
    }
}
