using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using MemberPresentation.ViewModel;
using PresentationLayer.View;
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
        #region "Controllers and Services"
        private readonly ParticipationController _participationController;
        private readonly SessionManagerService _sessionManager;
        private readonly INavigationService _navigationService;
        private bool _isClosing;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private ObservableCollection<TrainingSession> _pastTrainingSessions;
        #endregion

        #region "Constructor"
        public TrainingHistoryViewModel()
        {
            _participationController = new ParticipationController();
            _sessionManager = SessionManagerService.Instance; // Hämta Singleton-instansen
            _pastTrainingSessions = new ObservableCollection<TrainingSession>();
            _navigationService = new NavigationService();
            LoadPastTrainingSessions();
        }
        #endregion

        #region "Helper Methods"
        private void LoadPastTrainingSessions()
        {
            if (_isClosing)
            {
                return;
            }

            if (!_sessionManager.IsLoggedIn || _sessionManager.CurrentUser is not Member currentMember)
            {
                MessageBox.Show("No member is logged in or the current user is not a member.");
                return;
            }

            try
            {
                var pastParticipations = _participationController.GetPastParticipationsByMemberId(currentMember.MemberId);
                PastTrainingSessions.Clear(); // Rensa befintliga objekt
                foreach (var participation in pastParticipations)
                {
                    if (participation.TrainingSession != null)
                    {
                        PastTrainingSessions.Add(participation.TrainingSession); // Lägg till ett i taget
                    }
                }
            }
            catch (Exception ex)
            {
                if (!_isClosing) // Only show the message box if the application is not closing
                {
                    MessageBox.Show($"Error loading past training sessions: {ex.Message}");
                }
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }
        #endregion
    }
}
