using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Presentationlayer.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentationlayer.ViewModel
{
    public partial class ParticipationViewModel : ViewModelBase
    {
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private TrainingSession _trainingSession;

        [ObservableProperty]
        private ObservableCollection<Participation> _participations;

        [ObservableProperty]
        private Participation _selectedParticipation;

        [ObservableProperty]
        private ObservableCollection<Member> _availableMembers;

        [ObservableProperty]
        private Member _selectedMember;

        public ParticipationViewModel()
        {
            _participationController = new ParticipationController();
            _memberController = new MemberController();
            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, _participationController);
            _messageService = new MessageService();

            LoadInitialData();
        }

        private void LoadInitialData()
        {
            try
            {
                AvailableMembers = new ObservableCollection<Member>(_memberController.GetAllMembers());
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error loading members: {ex.Message}");
            }
        }

        public void LoadParticipations(TrainingSession trainingSession)
        {
            if (trainingSession == null)
            {
                _messageService.ShowErrorMessage("Training session is not provided.");
                return;
            }

            _trainingSession = trainingSession;
            try
            {
                var participations = _participationController.GetParticipationsByTrainingSessionId(trainingSession.TrainingSessionId);
                Participations = new ObservableCollection<Participation>(participations);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error loading participations: {ex.Message}");
            }
        }

        [RelayCommand]
        private void AddParticipant()
        {

            
            if (SelectedMember == null)
            {
                _messageService.ShowErrorMessage("Please select a participant to add.");
                return;
            }
            if (_trainingSession == null)
            {
                _messageService.ShowErrorMessage("Training session is not loaded correctly.");
                return;
            }

            if (_participationController.IsMemberAlreadyInSession(SelectedMember.MemberId, _trainingSession.TrainingSessionId))
            {
                _messageService.ShowErrorMessage($"Member {SelectedMember.FullName} is already added to this session!");
                return;
            }

            var participant = new Participation
            {
                ParticipationId = 0,
                TrainingSessionId = _trainingSession.TrainingSessionId,
                MemberId = SelectedMember.MemberId
            };

            try
            {
                _dataLoaderService.AddOrUpdateOrRemove(participant);
                LoadParticipations(_trainingSession);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error adding participant: {ex.Message}");
            }
            
        }

        [RelayCommand]
        private void RemoveParticipant()
        {
            if (SelectedParticipation == null || _trainingSession == null)
            {
                _messageService.ShowErrorMessage("Please select a participant to remove.");
                return;
            }

            _dataLoaderService.AddOrUpdateOrRemove(SelectedParticipation, false, 1);
            LoadParticipations(_trainingSession);
        }
    }
}
