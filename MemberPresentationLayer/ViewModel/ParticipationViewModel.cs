using Businesslayer;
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
    public partial class ParticipationViewModel : ViewModelBase
    {
        #region "Controllers and services"
        public static TrainingSession CurrentTrainingSession { get; set; }
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly IWindowService _windowService;
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;
        private readonly DataLoaderService _dataLoaderService;
        private TrainingSession trainingSession;       
        private Member currentMember;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private ObservableCollection<Participation> participations;

        [ObservableProperty]
        private int calories;

        [ObservableProperty]
        private BitmapImage coachImageSource;
        #endregion

        #region "Constructor"
        public ParticipationViewModel()
        {
            //Sätter det aktuella träningspassen
            trainingSession = CurrentTrainingSession;
            currentMember = SessionManagerService.Instance.CurrentUser as Member;

            _navigationService = new NavigationService();
            _messageService = new MessageService();
            _windowService = new WindowService();
            _participationController = new ParticipationController();
            _memberController = new MemberController();
            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, _participationController);

            //Skapar en tom observerbar samling för deltagande
            Participations = new ObservableCollection<Participation>();

            //Laddar initial data
            LoadParticipations();
            LoadCoachImage();
        }
        #endregion

        #region "Helper Properties"
        //Properties som exponerar data från trainingSession för att binda till UI
        public string ActivityName => trainingSession.ActivityName;
        public DateOnly StartDate => trainingSession.StartDate;
        public TimeOnly StartTime => trainingSession.StartTime;
        public TimeOnly EndTime => trainingSession.EndTime;
        public string Duration => $"{trainingSession.Duration}min";
        public string Location => trainingSession.Location;
        public string Description => trainingSession.Description;
        public string CoachFullName => trainingSession.Coach.FullName;
        #endregion

        #region "Helper methods"
        private void LoadParticipations()
        {
            // Rensar listan på deltagare för att undvika dubbletter när en ny bokning görs.
            Participations.Clear();

            //Hämtar deltagnade för det aktuella träningspasset via dataloader
            IEnumerable<Participation> currentTrainingSession = _dataLoaderService.LoadData(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId);
            foreach (Participation participants in currentTrainingSession)
            {
                Participations.Add(participants);
            }
            UpdateCaloriesForCurrentMember();
        }

        private void UpdateCaloriesForCurrentMember()
        {

            IEnumerable<Participation> participations = _participationController.GetParticipantByMemberIdAndTrainingSessionId(currentMember.MemberId, trainingSession.TrainingSessionId);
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
            if (_participationController.IsMemberAlreadyInSession(currentMember.MemberId, trainingSession.TrainingSessionId))
            {
                _messageService.MemberAlreadyBookedMessage("You are already booked to this training session");
                return;
            }
            else
            {
                Participation participation = new Participation
                {
                    MemberId = currentMember.MemberId,
                    TrainingSessionId = trainingSession.TrainingSessionId
                };
                _participationController.AddParticipation(participation);
            }
            LoadParticipations();
        }

        [RelayCommand]
        private void RemoveCurrentMemberFromParticipation()
        {
            IEnumerable<Participation> participations = _participationController.GetParticipationsByMemberId(currentMember.MemberId);
            Participation participation = participations.FirstOrDefault();
            if (participation != null)
            {
                _participationController.RemoveParticipation(participation);

            }
            else
            {
                _messageService.MemberNotBookedMessage("You are not booked to this training session");
            }
            LoadParticipations();
        }

        [RelayCommand]
        private void NavigateToTrainingSession()
        {
            _navigationService.NavigateToTrainingSession();
            _windowService.CloseWindow(); // Denna kod fungerar inte! #HELPNEEDED
        }

        private void LoadCoachImage()
        {
            if (trainingSession.Coach.UserPicture != null)
            {
                CoachImageSource = new BitmapImage(new Uri(trainingSession.Coach.UserPicture));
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
