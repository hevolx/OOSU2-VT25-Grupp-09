using CoachPresentation.Services;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;

namespace CoachPresentation.ViewModel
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
        private void NavigateToCoachMenu()
        {
            _navigationService.NavigateToCoachMenu();
        }

        /// <summary>
        /// Navigate to the View Members screen
        /// </summary>
        [RelayCommand]
        private void NavigateToEquipment()
        {
            _navigationService.NavigateToEquipment();
        }

        /// <summary>
        /// Navigate to the Training Session screen
        /// </summary>
        [RelayCommand]
        private void NavigateToTrainingSession()
        {
            _navigationService.NavigateToTrainingSessions();
        }

        /// <summary>
        /// Navigate to the Equipment Loan screen
        /// </summary>
        [RelayCommand]
        private void NavigateToParticipations(TrainingSession trainingSession)
        {
            _navigationService.NavigateToParticipations(trainingSession);
        }

        /// <summary>
        /// Navigate to the Member Profile screen
        /// </summary>
        [RelayCommand]
        private void NavigateToMembers()
        {
            _navigationService.NavigateToMembers();
        }

        /// <summary>
        /// Log out the current user
        /// </summary>
        [RelayCommand]
        private void LogOut()
        {
            _navigationService.LogOut();
        }
    }
}