using CoachPresentation.Services;
using CoachPresentation.ViewModel;
using Entities.Model;

namespace WebGUI.Services
{
    /// <summary>
    /// Coach-vyerna förutsätter en inloggad coach (och ibland ett valt träningspass).
    /// Om sidan öppnas direkt via adressen, t.ex. efter omladdning, skickas man till inloggningen.
    /// </summary>
    public static class CoachSession
    {
        public static Coach? Current => SessionManager.Instance.CurrentUser as Coach;

        public static string? RequireCoach()
        {
            return Current != null ? null : "coach";
        }

        public static string? RequireTrainingSession()
        {
            return RequireCoach() ?? (ParticipationViewModel.CurrentTrainingSession == null ? "coach/trainingsessions" : null);
        }
    }
}
