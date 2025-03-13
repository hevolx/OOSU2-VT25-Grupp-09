using Businesslayer;
using Entities.Model;
using System.Windows;

namespace Presentationlayer.Views.MembersView
{
    /// <summary>
    /// Vy för att se vilka medlemmar som deltar i ett träningspass
    /// </summary>
    public partial class ParticipationMemberView : Window
    {
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;
        private readonly DataLoaderService _dataLoaderService;
        private TrainingSession trainingSession;
        public ParticipationMemberView(TrainingSession selectedTrainingSession)
        {
            InitializeComponent();
            trainingSession = selectedTrainingSession;
            _participationController = new ParticipationController();
            _memberController = new MemberController();

            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, _participationController);

            // Ladda deltagare för den valda träningssessionen
            _dataLoaderService.LoadData(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId, ParticipationDataGrid);
        }       
    }
}
