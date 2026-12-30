using Entities.Model;
using MemberPresentation.Services;
using MemberPresentation.ViewModel;

namespace WebGUI.Services
{
    /// <summary>
    /// Medlemsvyerna förutsätter en inloggad medlem (och ibland ett valt träningspass).
    /// Om sidan öppnas direkt via adressen, t.ex. efter omladdning, skickas man till inloggningen.
    /// </summary>
    public static class MemberSession
    {
        public static string? RequireMember()
        {
            return SessionManagerService.Instance.CurrentUser is Member ? null : "member";
        }

        public static string? RequireTrainingSession()
        {
            return RequireMember() ?? (ParticipationViewModel.CurrentTrainingSession == null ? "member/trainingsessions" : null);
        }
    }
}
