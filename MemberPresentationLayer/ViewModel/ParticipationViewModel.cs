using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class ParticipationViewModel : NavigationViewModel
    {
        #region "Controllers and services"
        public static TrainingSession CurrentTrainingSession { get; set; }
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private TrainingSession _trainingSession;

        [ObservableProperty]
        private Member _currentMember;

        [ObservableProperty]
        private ObservableCollection<Participation> _participations;

        [ObservableProperty]
        private int _calories;

        [ObservableProperty]
        private BitmapImage _coachImageSource;
        #endregion

        #region "Constructor"
        public ParticipationViewModel()
        {
            // Instansiera
            TrainingSession = CurrentTrainingSession;
            Participations = new ObservableCollection<Participation>();
            CurrentMember = SessionManagerService.Instance.CurrentUser as Member;

            // Service
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();

            //Laddar initial data
            LoadParticipations();
            LoadCoachImage();
        }
        #endregion

        #region "Helper Properties"
        //Properties som exponerar data från trainingSession för att binda till UI
        public string ActivityName => TrainingSession.ActivityName;
        public DateOnly StartDate => TrainingSession.StartDate;
        public TimeOnly StartTime => TrainingSession.StartTime;
        public TimeOnly EndTime => TrainingSession.EndTime;
        public string Duration => $"{TrainingSession.Duration}min";
        public string Location => TrainingSession.Location;
        public string Description => TrainingSession.Description;
        public string CoachFullName => TrainingSession.Coach.FullName;
        #endregion

        #region "Helper methods"
        private void LoadParticipations()
        {
            // Rensar listan på deltagare för att undvika dubbletter när en ny bokning görs.
            Participations.Clear();

            //Hämtar deltagnade för det aktuella träningspasset via dataloader
            IEnumerable<Participation> currentTrainingSession = _dataLoaderService._participationController.GetParticipationsByTrainingSessionId(TrainingSession.TrainingSessionId);
            foreach (Participation participants in currentTrainingSession)
            {
                Participations.Add(participants);
            }
            UpdateCaloriesForCurrentMember();
        }

        private void UpdateCaloriesForCurrentMember()
        {

            IEnumerable<Participation> participations = _dataLoaderService._participationController.GetParticipantByMemberIdAndTrainingSessionId(CurrentMember.MemberId, TrainingSession.TrainingSessionId);
            Participation currentMemberParticipation = participations.FirstOrDefault();

            if (currentMemberParticipation == null)
            {
                Calories = 0;
                return;
            }
            else
            {
                Calories = currentMemberParticipation.Calories;
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void AddCurrentMemberToParticipation()
        {
            if (_dataLoaderService._participationController.IsMemberAlreadyInSession(CurrentMember.MemberId, TrainingSession.TrainingSessionId))
            {
                _messageService.MemberAlreadyBookedMessage("You are already booked to this training session");
                return;
            }
            else
            {
                Participation participation = new Participation
                {
                    MemberId = CurrentMember.MemberId,
                    TrainingSessionId = TrainingSession.TrainingSessionId
                };
                _dataLoaderService._participationController.AddParticipation(participation);
            }
            LoadParticipations();
        }

        [RelayCommand]
        private void RemoveCurrentMemberFromParticipation()
        {
            IEnumerable<Participation> participations = _dataLoaderService._participationController.GetParticipationsByMemberId(CurrentMember.MemberId);
            Participation participation = participations.FirstOrDefault();
            if (participation != null)
            {
                _dataLoaderService._participationController.RemoveParticipation(participation);

            }
            else
            {
                _messageService.MemberNotBookedMessage("You are not booked to this training session");
            }
            LoadParticipations();
        }

        private void LoadCoachImage()
        {
            if (TrainingSession.Coach.UserPicture != null)
            {
                CoachImageSource = new BitmapImage(new Uri(TrainingSession.Coach.UserPicture));
            }
        }

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.NavigateToMemberMeny();
        }
        #endregion
    }
}
