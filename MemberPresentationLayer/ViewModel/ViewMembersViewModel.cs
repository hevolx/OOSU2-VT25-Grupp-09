using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using MemberPresentation.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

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


        }
        #endregion

        #region "Commands"
        
        #endregion

        #region "Helper Methods"
        

        private void LoadMemberData()
        {
            if (SelectedMember != null)
            {
                LoadMemberImage();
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
            if (SelectedMember?.UserPicture != null)
            {
                try
                {
                    MemberImageSource = new BitmapImage(new Uri(SelectedMember.UserPicture));
                }
                catch (Exception ex)
                {
                    
                    MemberImageSource = null;
                }
            }
            else
            {
                MemberImageSource = null;
            }
        }
        #endregion
    }
}
