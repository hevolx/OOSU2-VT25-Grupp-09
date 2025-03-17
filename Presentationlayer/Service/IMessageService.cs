using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentationlayer.Service
{
    public interface IMessageService
    {
        void ShowSuccessMessage(string message);
        void ShowErrorMessage(string message);
    }
}
