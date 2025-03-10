using Businesslayer;
using Entities.Model;
using Presentationlayer.Views.CoachesView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Presentationlayer.Views.MembersView
{
    /// <summary>
    /// Vy för att att kunna se kommande träningspass
    /// Liknande kod som i ManageTrainingSessionsView
    /// </summary>
    public partial class ListUpcomingTrainingsessionsView : Window
    {
        private DataLoaderService _dataLoaderService;
        private TrainingSessionController _trainingSessionController;
        private CoachController _coachController;
        public ListUpcomingTrainingsessionsView()
        {
            InitializeComponent();
            _trainingSessionController = new TrainingSessionController();
            _coachController = new CoachController();
            _dataLoaderService = new DataLoaderService(null, null, null, _coachController, _trainingSessionController, null);

            
            _dataLoaderService.LoadData(_trainingSessionController.GetAllTrainingSessions, ListUpcomingTrainingsessionsDataGrid);
        }
        private void TrainingSessionsDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ListUpcomingTrainingsessionsDataGrid.SelectedItem is TrainingSession selectedTrainingSession)
            {
                // Create and show the new dialog
                ParticipationMemberView participationMemberView = new ParticipationMemberView(selectedTrainingSession);
                participationMemberView.ShowDialog();
            }
        }
    }
}
