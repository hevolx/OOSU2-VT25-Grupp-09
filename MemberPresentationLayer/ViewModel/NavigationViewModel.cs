using CommunityToolkit.Mvvm.Input;
using MemberPresentation.Services;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// Base view model class for navigation functionality
    /// </summary>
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
            _navigationService.NavigateToMemberMeny();
        }

        /// <summary>
        /// Navigate to the View Members screen
        /// </summary>
        [RelayCommand]
        private void NavigateToViewMembers()
        {
            _navigationService.NavigateToViewMembers();
        }

        /// <summary>
        /// Navigate to the Training Session screen
        /// </summary>
        [RelayCommand]
        private void NavigateToTrainingSession()
        {
            _navigationService.NavigateToTrainingSession();
        }

        /// <summary>
        /// Navigate to the Equipment Loan screen
        /// </summary>
        [RelayCommand]
        private void NavigateToEquipmentLoan()
        {
            _navigationService.NavigateToEquipmentLoan();
        }

        /// <summary>
        /// Navigate to the Member Profile screen
        /// </summary>
        [RelayCommand]
        private void NavigateToMemberProfile()
        {
            _navigationService.NavigateToMemberProfile();
        }

        /// <summary>
        /// Log out the current user
        /// </summary>
        [RelayCommand]
        private void Logout()
        {
            _navigationService.LogOut();
        }
    }
}