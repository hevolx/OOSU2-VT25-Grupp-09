using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using MemberPresentation.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MemberPresentation.ViewModel
{
    public partial class TrainingHistoryViewModel : ViewModelBase
    {
        private readonly ParticipationController _participationController;
        private readonly SessionManagerService _sessionManager;

        [ObservableProperty]
        private ObservableCollection<TrainingSession> _pastTrainingSessions;

        public TrainingHistoryViewModel()
        {
            _participationController = new ParticipationController();
            _sessionManager = SessionManagerService.Instance; // Hämta Singleton-instansen
            LoadPastTrainingSessions();
        }

        private void LoadPastTrainingSessions()
        {
            if (!_sessionManager.IsLoggedIn || _sessionManager.CurrentUser is not Member currentMember)
            {
                MessageBox.Show("No member is logged in or the current user is not a member.");
                return;
            }

            try
            {
                var pastParticipations = _participationController.GetPastParticipationsByMemberId(currentMember.MemberId);
                var sessions = new ObservableCollection<TrainingSession>();
                foreach (var participation in pastParticipations)
                {
                    if (participation.TrainingSession != null)
                    {
                        sessions.Add(participation.TrainingSession);
                    }
                }
                PastTrainingSessions = sessions;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading past training sessions: {ex.Message}");
            }
        }

        [RelayCommand]
        private void Close()
        {
            var window = Application.Current.Windows.OfType<TrainingHistoryViewModel>().FirstOrDefault();
            window?.Close();
        }
    }
}
