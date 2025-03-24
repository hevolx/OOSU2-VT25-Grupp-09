using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using System.Collections.ObjectModel;

namespace MemberPresentation.ViewModel
{
    public partial class ViewMembersViewModel : NavigationViewModel
    {
        #region "Controllers"
        private readonly MemberController _memberController;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private ObservableCollection<Member> members;
        #endregion

        #region "Constructor"
        public ViewMembersViewModel()
        {
            _memberController = new MemberController();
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
