using Businesslayer;
using Entities;
using System.Windows;

namespace Presentationlayer.Views.CoachesView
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
            _dataLoaderService.LoadData<Member>(_memberController.GetAllMembers, ParticipantComboBox);

            // Ladda deltagare för den valda träningssessionen
            _dataLoaderService.LoadData<Participation>(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId, ParticipationDataGrid);
        }

        private void AddParticipant_Click(object sender, RoutedEventArgs e)
        {
            if (ParticipantComboBox.SelectedItem is Member selectedMember)
            {
                if (_participationController.IsMemberAlreadyInSession(selectedMember.MemberId, trainingSession.TrainingSessionId))
                {
                    MessageBox.Show($"Member {selectedMember.FullName} is already added to this session!", "Duplicate Entry", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    Participation participant = new Participation
                    {
                        ParticipationId = 0,
                        TrainingSessionId = trainingSession.TrainingSessionId,
                        MemberId = selectedMember.MemberId,
                    };
                    _dataLoaderService.AddOrUpdateOrRemove<Participation>(participant);
                }

                _dataLoaderService.LoadData<Participation>(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId, ParticipationDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a participant to add.");
            }
        }

        private void RemoveParticipant_Click(object sender, RoutedEventArgs e)
        {
            if (ParticipationDataGrid.SelectedItem is Participation selectedParticipation)
            {
                _dataLoaderService.AddOrUpdateOrRemove<Participation>(selectedParticipation, false, 1);
                _dataLoaderService.LoadData<Participation>(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId, ParticipationDataGrid);
            }
            else
            {
                MessageBox.Show("Please select a participant to remove.");
            }
        }
    }
}
