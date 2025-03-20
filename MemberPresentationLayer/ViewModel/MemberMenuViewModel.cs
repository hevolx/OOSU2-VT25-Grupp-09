using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class MemberMenuViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;

        public MemberMenuViewModel()
        {
            Member currentMember = SessionManagerService.Instance.CurrentUser as Member;
            _navigationService = new NavigationService();

        }

        [RelayCommand]
        private void NavigateToTrainingSession()
        {
            _navigationService.NavigateToTrainingSession();
        }

        [RelayCommand]
        private void NavigateToEquipmentLoan()
        {
            _navigationService.NavigateToEquipmentLoan();
        }

        [RelayCommand]
        private void NavigateToMemberProfile()
        {
            _navigationService.NavigateToMemberProfile();
        }

        [RelayCommand]

        private void NavigateToViewMembers()
        {
            _navigationService.NavigateToViewMembers();
        }

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }


    }
}
