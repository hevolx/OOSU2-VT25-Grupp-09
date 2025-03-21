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
    public partial class MemberProfileViewModel : ViewModelBase
    {
        // This static property holds the current training session.
        // It can be accessed from anywhere in the application without needing an instance of ParticipationViewModel.
        #region "Controllers"
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;
        private readonly INavigationService _navigationService;
        private readonly IFileDialogService _fileDialogService;
        #endregion

        //private readonly INavigationService _navigationService;
        //private readonly IMessageService _messageService;
        //private readonly IWindowService _windowService;
        //private readonly MemberController _memberController;

        #region "Properties"
        [ObservableProperty]
        private Member currentMember;

        [ObservableProperty]
        private string fullName;

        [ObservableProperty]
        private int points;

        [ObservableProperty]
        private bool isEditMode;

        [ObservableProperty]
        private BitmapImage memberImageSource;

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
        #endregion

        #region "Edit Mode Properties"
        [ObservableProperty]
        private Member editMember;
        #endregion


        #region "Constructor"
        public MemberProfileViewModel()
        {
            _fileDialogService = new FileDialogService();

            currentMember = SessionManagerService.Instance.CurrentUser as Member;
            editMember = new Member
            {
                FirstName = currentMember.FirstName,
                LastName = currentMember.LastName,
                UserName = currentMember.UserName,
                Password = currentMember.Password,
                UserPicture = currentMember.UserPicture,
                PhoneNumber = currentMember.PhoneNumber,
                Email = currentMember.Email,
                Weight = currentMember.Weight
            };
            //_navigationService = new NavigationService();
            //_messageService = new MessageService();
            //_windowService = new WindowService();
            _participationController = new ParticipationController();
            _navigationService = new NavigationService();
            _memberController = new MemberController();
            //_memberController = new MemberController();
            //_dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, _participationController);

            Participations = new ObservableCollection<Participation>();

            // Ladda deltagare för den valda träningssessionen
            // TODO: Fixa så att LoadData-metoden lägger till participants i Participations.
            //_dataLoaderService.LoadData(_participationController.GetParticipationsByTrainingSessionId, trainingSession.TrainingSessionId);

            LoadCalorieData();
            LoadMemberImage();
            FullName = CurrentMember.FullName;
            Points = CurrentMember.Points;
        }
        #endregion

        #region "Helper Properties"
        #endregion

        [RelayCommand]
        private void ViewTrainingHistory()
        {
            _navigationService.ViewTrainingHistory();
        }

        #region "Helper Methods"
        private bool IsMemberValid() => CurrentMember != null;

        private void LoadCalorieData()
        {
            // IEnumerable<Participation>
            IEnumerable<Participation> allParticipations = _participationController.GetParticipationsByMemberId(CurrentMember.MemberId);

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

        private void LoadMemberImage()
        {
            if (CurrentMember.UserPicture != null)
            {
                MemberImageSource = new BitmapImage(new Uri(CurrentMember.UserPicture));
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand(CanExecute = nameof(IsMemberValid))]
        private void Edit()
        {
            IsEditMode = !IsEditMode;
        }

        [RelayCommand(CanExecute = nameof(IsMemberValid))]
        private void Save()
        {
            // Update current member with edited values
            CurrentMember.FirstName = EditMember.FirstName;
            CurrentMember.LastName = EditMember.LastName;
            CurrentMember.UserName = EditMember.UserName;
            CurrentMember.Password = EditMember.Password;
            CurrentMember.UserPicture = EditMember.UserPicture;
            CurrentMember.PhoneNumber = EditMember.PhoneNumber;
            CurrentMember.Email = EditMember.Email;
            CurrentMember.Weight = EditMember.Weight;

            // Save changes to the database
            _memberController.UpdateMember(CurrentMember);
            FullName = CurrentMember.FullName;
            IsEditMode = false;
        }

        [RelayCommand(CanExecute = nameof(IsMemberValid))]
        private void Cancel()
        {
            // Revert changes
            EditMember.FirstName = CurrentMember.FirstName;
            EditMember.LastName = CurrentMember.LastName;
            EditMember.UserName = CurrentMember.UserName;
            EditMember.Password = CurrentMember.Password;
            EditMember.UserPicture = CurrentMember.UserPicture;
            EditMember.PhoneNumber = CurrentMember.PhoneNumber;
            EditMember.Email = CurrentMember.Email;
            EditMember.Weight = CurrentMember.Weight;

            IsEditMode = false;
        }

        [RelayCommand(CanExecute = nameof(IsMemberValid))]
        private void UploadImage()
        {
            string filePath = _fileDialogService.OpenFileDialog("Image files (*.png;*.jpg)|*.png;*.jpg", "Select a profile picture");

            if (!string.IsNullOrEmpty(filePath))
            {
                EditMember.UserPicture = filePath;
                MemberImageSource = _fileDialogService.LoadImage(filePath);
            }
        }

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }

        [RelayCommand]
        private void ShowPoints()
        {

        }
        #endregion

    }
}
