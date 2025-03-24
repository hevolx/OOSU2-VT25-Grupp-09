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
        #region "Controllers"
        private readonly ParticipationController _participationController;
        private readonly MemberController _memberController;
        private readonly INavigationService _navigationService;
        private readonly IFileDialogService _fileDialogService;
        private readonly IMessageService _messageService;
        #endregion

        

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
            
            _participationController = new ParticipationController();
            _navigationService = new NavigationService();
            _memberController = new MemberController();
            _messageService = new MessageService();
            

            Participations = new ObservableCollection<Participation>();

            

            LoadCalorieData();
            LoadMemberImage();
            FullName = CurrentMember.FullName;
            Points = CurrentMember.Points;
        }
        #endregion

        #region "Helper Properties"
        #endregion

        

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
        /// <summary>
        /// CanExeute kopplar komandot till metoden IsMemberValid, vilket avgör om kommandot kan exekveras
        /// </summary>
        [RelayCommand(CanExecute = nameof(IsMemberValid))]
        private void Edit()
        {
            IsEditMode = !IsEditMode;
        }

        [RelayCommand(CanExecute = nameof(IsMemberValid))]
        private void Save()
        {
            if (string.IsNullOrEmpty(EditMember.PhoneNumber) || !EditMember.PhoneNumber.All(char.IsDigit))
            {
                _messageService.ShowErrorMessage("Phone number must contain only numbers.");
                return; // Avbryter sparandet om valideringen misslyckas
            }

            // Kontrollera om Email innehåller ett "@"-tecken
            if (string.IsNullOrEmpty(EditMember.Email) || !EditMember.Email.Contains("@"))
            {
                _messageService.ShowErrorMessage("Email must contain an '@' symbol.");
                return; // Avbryter sparandet om valideringen misslyckas
            }

            // Uppdaterar nuvarande member med ny information
            CurrentMember.FirstName = EditMember.FirstName;
            CurrentMember.LastName = EditMember.LastName;
            CurrentMember.UserName = EditMember.UserName;
            CurrentMember.Password = EditMember.Password;
            CurrentMember.UserPicture = EditMember.UserPicture;
            CurrentMember.PhoneNumber = EditMember.PhoneNumber;
            CurrentMember.Email = EditMember.Email;
            CurrentMember.Weight = EditMember.Weight;

            // Sparar ändringarna till databasen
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
        private void ViewTrainingHistory()
        {
            _navigationService.ViewTrainingHistory();
        
        }
        #endregion

    }
}
