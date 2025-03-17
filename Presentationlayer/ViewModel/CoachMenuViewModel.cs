using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Presentationlayer.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentationlayer.ViewModel
{
    public partial class CoachMenuViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;

        

        public CoachMenuViewModel()
        {
            Coach currentMember = SessionManager.Instance.CurrentUser as Coach;
            _navigationService = new NavigationService();
        }

        [RelayCommand]
        private void NavigateToEquipment()
        {
            _navigationService.NavigateToEquipment();
        }

        [RelayCommand]
        private void NavigateToMembers()
        {
            _navigationService.NavigateToMembers();
        }

        [RelayCommand]
        private void NavigateToTrainingSessions()
        {
            _navigationService.NavigateToTrainingSessions();
        }
    }
}
