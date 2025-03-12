using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentationLayer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemberPresentationLayer.ViewModel
{
    public partial class MemberMenuViewModel : ViewModelBase
    {
        private readonly MemberController _memberController;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private Member currentMember;

        public MemberMenuViewModel()
        {
            _memberController = new MemberController();
            _navigationService = new NavigationService();
            LoadCurrentMember();
            
        }

        


        [RelayCommand]
        private void LoadCurrentMember()
        {
            // Hämta den inloggade användaren från SessionManager
            var user = SessionManager.Instance.CurrentUser;

            if (user is Member member)
            {
                CurrentMember = member; // Sätt den inloggade medlemmen
            }
            else
            {
                //Fyll på
            }
        }
    }
}
