using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using System.Windows.Media.Imaging;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class MemberMenuViewModel : ViewModelBase
    {
        #region "Service"
        private readonly INavigationService _navigationService;
        #endregion

        [ObservableProperty]
        private Member currentMember;

        [ObservableProperty]
        private string fullName;

        [ObservableProperty]
        private BitmapImage memberImageSource;

        #region "Constructor"
        public MemberMenuViewModel()
        {
            CurrentMember = SessionManagerService.Instance.CurrentUser as Member;
            _navigationService = new NavigationService();

            LoadMemberImage();
            FullName = CurrentMember.FullName;
        }


        private void LoadMemberImage()
        {
            if (CurrentMember.UserPicture != null)
            {
                MemberImageSource = new BitmapImage(new Uri(CurrentMember.UserPicture));
            }
        }
        #endregion

        #region "Commands"
        /// <summary>
        ///  Alla commands här använder sig av navigation service för att följa dependency inversion
        /// </summary>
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
        #endregion

    }
}
