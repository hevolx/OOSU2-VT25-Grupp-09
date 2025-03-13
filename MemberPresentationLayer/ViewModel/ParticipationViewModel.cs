using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentationLayer.Services;

namespace MemberPresentationLayer.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class ParticipationViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;

        public ParticipationViewModel()
        {
            Member currentMember = SessionManager.Instance.CurrentUser as Member;
            _navigationService = new NavigationService();

        }

        [RelayCommand]
        private void NavigateToTrainingSession()
        {
            _navigationService.NavigateToTrainingSession();
        }
    }
}
