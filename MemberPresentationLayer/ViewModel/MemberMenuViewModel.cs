using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;

namespace MemberPresentationLayer.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class MemberMenuViewModel : ObservableObject
    {
        [ObservableProperty]
        private string welcomeMessage;

        public MemberMenuViewModel()
        {
            Member currentMember = SessionManager.Instance.CurrentUser as Member;
            WelcomeMessage = currentMember != null ? $"Hello, {currentMember.FullName}" : "No user logged in";
        }
    }
}
