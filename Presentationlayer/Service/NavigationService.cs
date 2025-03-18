using Entities.Model;
using Presentationlayer.ViewModel;
using Presentationlayer.Views.CoachesView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Presentationlayer.Service
{
    public class NavigationService : INavigationService
    {
        public void NavigateToEquipment()
        {
            ManageEquipmentView equipmentView = new ManageEquipmentView();
            equipmentView.Show();
        }

        public void NavigateToMembers()
        {
            ManageMemberView memberView = new ManageMemberView();
            memberView.Show();
        }

        public void NavigateToTrainingSessions()
        {
            ManageTrainingSessionsView trainingView = new ManageTrainingSessionsView();
            trainingView.ShowDialog();
        }

        public void NavigateToCoachMenu()
        {
            CoachMenuView coachMenuView = new CoachMenuView();
            coachMenuView.Show();
        }

        public void NavigateToParticipations(TrainingSession trainingSession)
        {
            if (trainingSession == null)
            {
                MessageBox.Show("No training session selected.");
                return;
            }

            var participationView = new ParticipationView();
            if (participationView.DataContext is ParticipationViewModel viewModel)
            {
                viewModel.LoadParticipations(trainingSession);
            }
            participationView.ShowDialog();
        }
    }
}
