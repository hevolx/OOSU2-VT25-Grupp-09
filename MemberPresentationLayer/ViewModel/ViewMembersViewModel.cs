using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;

namespace MemberPresentation.ViewModel
{
    public partial class ViewMembersViewModel : NavigationViewModel
    {
        #region "Controllers"
        private readonly MemberController _memberController;
        private readonly INavigationService _navigationService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private ObservableCollection<Member> members;
        #endregion

        #region "Constructor"
        public ViewMembersViewModel()
        {
            _memberController = new MemberController();
            _navigationService = new NavigationService();
            Members = new ObservableCollection<Member>(); // Initialize the Members collection

            LoadMemberData();
        }
        #endregion


        #region "Helper Methods"
        private void LoadMemberData()
        {
            Members.Clear();
            IEnumerable<Member> allMembers = _memberController.GetAllMembers();
            foreach (Member member in allMembers)
            {
                Members.Add(member);
            }
        }
        #endregion
    }
}
