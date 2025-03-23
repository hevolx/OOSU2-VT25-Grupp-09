using CommunityToolkit.Mvvm.Input;
using MemberPresentation.Services;

namespace MemberPresentation.ViewModel
{
    public abstract partial class NavigationViewModel : ViewModelBase
    {
        protected readonly INavigationService _navigationService;

        public NavigationViewModel()
        {
            _navigationService = new NavigationService();
        }

        /// <summary>
        ///  Alla commands här använder sig av navigation service för att följa dependency inversion
        /// </summary>
        [RelayCommand]
        private void NavigateToMemberMenu()
        {
            _navigationService.NavigateToMemberProfile();
        }

        [RelayCommand]
        private void NavigateToViewMembers()
        {
            _navigationService.NavigateToViewMembers();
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
    }
}