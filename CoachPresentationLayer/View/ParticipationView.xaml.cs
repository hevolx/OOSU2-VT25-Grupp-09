using Businesslayer;
using Entities.Model;
using PresentationLayer.Services;
using System.Windows;

namespace CoachPresentation.View
{
    /// <summary>
    /// Interaction logic for TrainingSessionView.xaml
    /// </summary>
    public partial class ParticipationView : Window
    {
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;
        private readonly DataLoaderService _dataLoaderService;
        private TrainingSession trainingSession;
        public ParticipationView(TrainingSession selectedTrainingSession)
        {
            InitializeComponent();
            trainingSession = selectedTrainingSession;
            _participationController = new ParticipationController();
            _memberController = new MemberController();

            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, _participationController);

            // Ladda alla medlemmar in till en ComboBox
            _dataLoaderService.LoadData(_memberController.GetAllMembers, ParticipantComboBox);

            // Ladda deltagare för den valda träningssessionen
            _dataLoaderService.LoadData(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId, ParticipationDataGrid);
        }

        #region "Add participant"
        private void AddParticipant_Click(object sender, RoutedEventArgs e)
        {
            if (ParticipantComboBox.SelectedItem is Member selectedMember)
            {
                // Kollar om medlemmen redan är tillagd i träningssessionen
                if (_participationController.IsMemberAlreadyInSession(selectedMember.MemberId, trainingSession.TrainingSessionId))
                {
                    MessageBox.Show($"Member {selectedMember.FullName} is already added to this session!", "Duplicate Entry", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                //Skapar en ny instans av participation och lägger till i databasen
                else
                {
                    Participation participant = new Participation
                    {
                        ParticipationId = 0,
                        TrainingSessionId = trainingSession.TrainingSessionId,
                        MemberId = selectedMember.MemberId,
                    };
                    _dataLoaderService.AddOrUpdateOrRemove(participant);
                }

                _dataLoaderService.LoadData(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId, ParticipationDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a participant to add.");
            }
        }
        #endregion

        #region "Remove participant"
        private void RemoveParticipant_Click(object sender, RoutedEventArgs e)
        {
            if (ParticipationDataGrid.SelectedItem is Participation selectedParticipation)
            {
                _dataLoaderService.AddOrUpdateOrRemove(selectedParticipation, false, 1);
                _dataLoaderService.LoadData(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId, ParticipationDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a participant to remove.");
            }
        }
        #endregion
    }
}
