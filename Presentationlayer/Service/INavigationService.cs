using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentationlayer.Service
{
    public interface INavigationService
    {
        void NavigateToEquipment();
        void NavigateToMembers();
        void NavigateToTrainingSessions();
        void NavigateToCoachMenu(); 
        void NavigateToParticipations(TrainingSession trainingSession);
    }
}
