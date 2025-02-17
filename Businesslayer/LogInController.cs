using Datalayer;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer
{
    public class LogInController
    {
        private readonly IUnitOfWork _unitOfWork;

        public LogInController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public User AuthenticateUser(string username, string password)
        {
            var coach = _unitOfWork.Coaches.GetAll()
                .FirstOrDefault(c => c.UserName == username && c.Password == password);

            if (coach != null) return coach;

            var member = _unitOfWork.Members.GetAll()
                .FirstOrDefault(m => m.UserName == username && m.Password == password);

            return member;
        }
    }
}
