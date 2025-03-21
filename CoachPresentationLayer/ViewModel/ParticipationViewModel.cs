using Businesslayer;
using CoachPresentation.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using System.Collections.ObjectModel;

namespace CoachPresentation.ViewModel
{
    public partial class ParticipationViewModel : ViewModelBase
    {
        #region "Controller and Services"
        // Controller
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;

        // Services
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        #endregion

        #region "Properties"
        public static TrainingSession CurrentTrainingSession { get; set; }

        [ObservableProperty]
        private TrainingSession _trainingSession;

        [ObservableProperty]
        private ObservableCollection<Participation> _participations;

        [ObservableProperty]
        private Participation _selectedParticipation;

        [ObservableProperty]
        private ObservableCollection<Member> _availableMembers;

        [ObservableProperty]
        private Member _selectedMember;
        #endregion

        #region "Constructor"
        public ParticipationViewModel()
        {
            // Controller
            _participationController = new ParticipationController();
            _memberController = new MemberController();

            // Services
            _messageService = new MessageService();
            _navigationService = new NavigationService();

            // Instansiera collections
            Participations = new ObservableCollection<Participation>();
            AvailableMembers = new ObservableCollection<Member>();
            TrainingSession = CurrentTrainingSession;
            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, _participationController);

            // Metod för att ladda in data vid start
            LoadAvailableMembers();
            LoadParticipations();
        }
        #endregion

        #region "Helper method"
        private void LoadAvailableMembers()
        {
            AvailableMembers.Clear();
            IEnumerable<Member> availableMembers = _memberController.GetAllMembers();
            foreach (Member member in availableMembers)
            {
                AvailableMembers.Add(member);
            }
        }

        public void LoadParticipations()
        {
            Participations.Clear();
            IEnumerable<Participation> participations = _participationController.GetParticipationsByTrainingSessionId(TrainingSession.TrainingSessionId);
            foreach (Participation participation in participations)
            {
                Participations.Add(participation);
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void AddParticipant()
        {


            if (SelectedMember == null)
            {
                _messageService.ShowErrorMessage("Please select a participant to add.");
                return;
            }
            if (TrainingSession == null)
            {
                _messageService.ShowErrorMessage("Training session is not loaded correctly.");
                return;
            }

            if (_participationController.IsMemberAlreadyInSession(SelectedMember.MemberId, TrainingSession.TrainingSessionId))
            {
                _messageService.ShowErrorMessage($"Member {SelectedMember.FullName} is already added to this session!");
                return;
            }

            Participation participant = new Participation
            {
                TrainingSessionId = TrainingSession.TrainingSessionId,
                MemberId = SelectedMember.MemberId
            };

            try
            {
                _dataLoaderService.AddOrUpdateOrRemove(participant);
                LoadParticipations();
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error adding participant: {ex.Message}");
            }

        }

        [RelayCommand]
        private void RemoveParticipant()
        {
            if (SelectedParticipation == null || TrainingSession == null)
            {
                _messageService.ShowErrorMessage("Please select a participant to remove.");
                return;
            }

            _dataLoaderService.AddOrUpdateOrRemove(SelectedParticipation, false, 1);
            LoadParticipations();
        }

        [RelayCommand]
        private void ToggleAttendance(Participation participation)
        {
            if (participation == null)
            {
                _messageService.ShowErrorMessage("Please select a participant first.");
                return;
            }

            try
            {
                _participationController.MarkAttendance(participation.ParticipationId, !participation.HasAttended);
                LoadParticipations(); // Reload to refresh the view
                _messageService.ShowSuccessMessage($"Attendance updated for {participation.Member?.FullName}");
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error updating attendance: {ex.Message}");
            }
        }

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }
        #endregion
    }
}
