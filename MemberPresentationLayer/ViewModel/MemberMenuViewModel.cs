using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

        public MemberMenuViewModel()
        {
            _memberController = new MemberController();
            _navigationService = new NavigationService();
            currentMember = new MemberController();
        }

        [ObservableProperty]
        private MemberController currentMember;


        [RelayCommand]
        private void LoadCurrentMember()
        {
            
        }
    }
}
