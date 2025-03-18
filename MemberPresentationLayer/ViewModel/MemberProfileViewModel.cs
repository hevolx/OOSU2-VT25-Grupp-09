using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class MemberProfileViewModel : ViewModelBase
    {
        // This static property holds the current training session.
        // It can be accessed from anywhere in the application without needing an instance of ParticipationViewModel.
        public static TrainingSession CurrentTrainingSession { get; set; }
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly IWindowService _windowService;
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;
        private readonly DataLoaderService _dataLoaderService;
        private Participation participation;

        private Member currentMember;

        [ObservableProperty]
        private ObservableCollection<Participation> participations;

        [ObservableProperty]
        private int calories;

        [ObservableProperty]
        private int dailyCalories;

        [ObservableProperty]
        private int weeklyCalories;

        [ObservableProperty]
        private int monthlyCalories;

        public MemberProfileViewModel()
        {
            currentMember = SessionManagerService.Instance.CurrentUser as Member;

            _navigationService = new NavigationService();
            _messageService = new MessageService();
            _windowService = new WindowService();
            _participationController = new ParticipationController();
            _memberController = new MemberController();
            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, _participationController);

            Participations = new ObservableCollection<Participation>();

            // Ladda deltagare för den valda träningssessionen
            // TODO: Fixa så att LoadData-metoden lägger till participants i Participations.
            //_dataLoaderService.LoadData(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId);

            LoadCalorieData();
        }

        public string FullName => currentMember.FullName;
        //public DateOnly StartDate => trainingSession.StartDate;
        //public TimeOnly StartTime => trainingSession.StartTime;
        //public TimeOnly EndTime => trainingSession.EndTime;
        //public string Duration => $"{trainingSession.Duration}min";
        //public string Location => trainingSession.Location;
        //public string Description => trainingSession.Description;
        //public string CoachFullName => trainingSession.Coach.FullName;

        //private void UpdateCaloriesForCurrentMember()
        //{

        //    IEnumerable<Participation> participations = _participationController.GetParticipantByMemberIdAndTrainingSessionId(currentMember.MemberId, trainingSession.TrainingSessionId);
        //    Participation currentMemberParticipation = participations.FirstOrDefault();

        //    if (currentMemberParticipation == null)
        //    {
        //        Calories = 0;
        //        return;
        //    }
        //    else
        //    {
        //        Calories = currentMemberParticipation.Calories;
        //    }
        //}

        private void LoadCalorieData()
        {
            // IEnumerable<Participation>
            IEnumerable<Participation> allParticipations = _participationController.GetParticipationsByMemberId(currentMember.MemberId);

            // Calculate daily calories
            DailyCalories = allParticipations
                .Where(p => p.TrainingSession.StartDate == DateOnly.FromDateTime(DateTime.Today))
                .Sum(p => p.Calories);

            // Calculate weekly calories 
            DateOnly startOfWeek = DateOnly.FromDateTime(DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek));
            WeeklyCalories = allParticipations
                .Where(p => p.TrainingSession.StartDate >= startOfWeek)
                .Sum(p => p.Calories);

            // Calculate monthly calories
            DateOnly startOfMonth = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
            MonthlyCalories = allParticipations
                .Where(p => p.TrainingSession.StartDate >= startOfMonth)
                .Sum(p => p.Calories);
        }

        //public void UpdatePlots()
        //{
        //    var allParticipations = _participationController.GetParticipationsByMemberId(currentMember.MemberId);

        //    // Update daily plot
        //    var dailyData = allParticipations
        //        .Where(p => p.TrainingSession.StartDate == DateOnly.FromDateTime(DateTime.Today))
        //        .GroupBy(p => p.TrainingSession.StartTime.Hour)
        //        .OrderBy(g => g.Key)
        //        .Select(g => new { Hour = g.Key, Calories = g.Sum(p => p.Calories) })
        //        .ToList();

        //    // Similar updates for weekly and monthly plots...
        //    // Implementation depends on how you want to visualize the data
        //}
    }
}
