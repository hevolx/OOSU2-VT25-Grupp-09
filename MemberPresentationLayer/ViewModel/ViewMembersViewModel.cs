using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;

namespace MemberPresentation.ViewModel
{
    public partial class ViewMembersViewModel : NavigationViewModel
    {
        #region "Service"
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private ObservableCollection<Member> _members;

        [ObservableProperty]
        private ObservableCollection<Member> _result;
        #endregion

        #region "Constructor"
        public ViewMembersViewModel()
        {
            // Instansiera
            Members = new ObservableCollection<Member>();
            Result = new ObservableCollection<Member>();

            // Service
            _dataLoaderService = new DataLoaderService();

            // Metod
            LoadMemberData();
        }
        #endregion


        #region "Helper Methods"
        private void LoadMemberData()
        {
            Members.Clear();
            Result.Clear();
            IEnumerable<Member> allMembers = _dataLoaderService._memberController.GetAllMembers();
            foreach (Member member in allMembers)
            {
                Members.Add(member);
            }
            var result = from x in Members
                         orderby x.Points descending
                         select x;
            foreach (Member sortedMember in result)
            {
                Result.Add(sortedMember);
            }
        }
        #endregion
    }
}
