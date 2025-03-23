using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// ViewModel for handling the login functionality.
    /// </summary>
    public partial class MemberMenuViewModel : NavigationViewModel
    {
        #region "Controllers and Service"
        private readonly ParticipationController _participationController;
        #endregion
        [ObservableProperty]
        private ObservableCollection<TrainingSession> _pastTrainingSessions;

        [ObservableProperty]
        private Member currentMember;

        [ObservableProperty]
        private string fullName;

        [ObservableProperty]
        private BitmapImage memberImageSource;

        [ObservableProperty]
        private int points;

        [ObservableProperty]
        private int monthlyCalories;


        #region "Constructor"
        public MemberMenuViewModel()
        {
            CurrentMember = SessionManagerService.Instance.CurrentUser as Member;
            _participationController = new ParticipationController();
            PastTrainingSessions = new ObservableCollection<TrainingSession>();


            LoadCalorieData();
            LoadMemberImage();
            LoadPastTrainingSessions();
            FullName = CurrentMember.FullName;
            Points = CurrentMember.Points;
        }
        #endregion

        #region "Helper methods"
        private void LoadPastTrainingSessions()
        {
            PastTrainingSessions.Clear(); // Rensa befintliga objekt
            IEnumerable<Participation> pastParticipations = _participationController.GetPastParticipationsByMemberId(CurrentMember.MemberId);
            foreach (Participation participation in pastParticipations)
            {
                if (participation.TrainingSession != null)
                {
                    PastTrainingSessions.Add(participation.TrainingSession); // Lägg till ett i taget
                }
                else
                {
                    return;
                }
            }
        }

        private void LoadCalorieData()
        {
            // IEnumerable<Participation>
            IEnumerable<Participation> allParticipations = _participationController.GetParticipationsByMemberId(CurrentMember.MemberId);

            // Calculate monthly calories
            DateOnly startOfMonth = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
            MonthlyCalories = allParticipations
                .Where(p => p.TrainingSession.StartDate >= startOfMonth)
                .Sum(p => p.Calories);
        }

        private void LoadMemberImage()
        {
            if (CurrentMember.UserPicture != null)
            {
                MemberImageSource = new BitmapImage(new Uri(CurrentMember.UserPicture));
            }
        }
        #endregion

        #region "Commands"
        #endregion

    }
}
