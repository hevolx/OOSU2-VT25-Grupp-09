using Entities.Model;
using MemberPresentationLayer.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemberPresentationLayer.Services
{
    public class NavigationService : INavigationService
    {
        public void NavigateToMemberMeny(Member member)
        {
            MemberMenuView memberMenuView = new MemberMenuView(member);
            memberMenuView.ShowDialog();
        }
    }
}
