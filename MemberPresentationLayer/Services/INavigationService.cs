using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemberPresentationLayer.Services
{
    public interface INavigationService
    {
        void NavigateToMemberMeny(Entities.Model.Member user);
    }
}
