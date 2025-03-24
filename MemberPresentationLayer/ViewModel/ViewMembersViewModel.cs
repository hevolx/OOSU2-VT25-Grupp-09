using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace MemberPresentation.ViewModel
{
    public partial class ViewMembersViewModel : ViewModelBase
    {
        #region "Controllers"
        private readonly MemberController _memberController;
        private readonly INavigationService _navigationService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private ObservableCollection<Member> members;

        [ObservableProperty]
        private int points;

        [ObservableProperty]
        private Member selectedMember;

        [ObservableProperty]
        private BitmapImage memberImageSource;

        [ObservableProperty]
        private bool isMemberSelected;
        #endregion

        #region "Constructor"
        public ViewMembersViewModel()
        {
            _memberController = new MemberController();
            _navigationService = new Services.NavigationService();

            // Ladda alla medlemmar
            Members = new ObservableCollection<Member>(_memberController.GetAllMembers());


            
            PropertyChanged += (s, e) =>
            {
                //Kontrollerar om den egenskap som ändrades är SelectedMember
                if (e.PropertyName == nameof(SelectedMember))
                {
                    //Om Selected member ändras, laddas ny member
                    LoadMemberData();
                }
            };



            LoadMemberData();

        }
        #endregion

        #region "Helper Methods"
        private void LoadMemberData()
        {
            if (SelectedMember != null)
            {
                LoadMemberImage();
                Points = SelectedMember.Points;
                IsMemberSelected = true;

            }
            else
            {
                MemberImageSource = null;
                IsMemberSelected = false;
            }
        }

        private void LoadMemberImage()
        {
            if (SelectedMember.UserPicture != null)
            {
                MemberImageSource = new BitmapImage(new Uri(SelectedMember.UserPicture));
            }
        }
        #endregion
    }
}
