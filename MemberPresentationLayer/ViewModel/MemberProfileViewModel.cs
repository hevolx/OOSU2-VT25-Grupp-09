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
    public partial class MemberProfileViewModel : NavigationViewModel
    {
        #region "Controllers"
        private readonly DataLoaderService _dataLoaderService;
        private readonly IFileDialogService _fileDialogService;
        private readonly IMessageService _messageService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private Member _currentMember;

        [ObservableProperty]
        private string _fullName;

        [ObservableProperty]
        private int _points;

        [ObservableProperty]
        private bool _isEditMode;

        [ObservableProperty]
        private BitmapImage _memberImageSource;

        [ObservableProperty]
        private ObservableCollection<Participation> _participations;

        [ObservableProperty]
        private int _calories;

        [ObservableProperty]
        private int _dailyCalories;

        [ObservableProperty]
        private int _weeklyCalories;

        [ObservableProperty]
        private int _monthlyCalories;
        #endregion

        #region "Edit Mode Properties"
        [ObservableProperty]
        private Member _editMember;
        #endregion


        #region "Constructor"
        public MemberProfileViewModel()
        {
            // Service
            _fileDialogService = new FileDialogService();
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();

            // Instansiera
            CurrentMember = SessionManagerService.Instance.CurrentUser as Member;
            Participations = new ObservableCollection<Participation>();
            EditMember = new Member
            {
                FirstName = _currentMember.FirstName,
                LastName = _currentMember.LastName,
                UserName = _currentMember.UserName,
                Password = _currentMember.Password,
                UserPicture = _currentMember.UserPicture,
                PhoneNumber = _currentMember.PhoneNumber,
                Email = _currentMember.Email,
                Weight = _currentMember.Weight
            };

            // Metoder
            LoadMemberImage();

            // Instansiera efter metoderna körts
            FullName = CurrentMember.FullName;
            Points = CurrentMember.Points;
        }
        #endregion

        #region "Helper Methods"
        private bool IsMemberValid() => CurrentMember != null;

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
            _dataLoaderService._memberController.UpdateMember(CurrentMember);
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
            _navigationService.NavigateToMemberMeny();
        }

        [RelayCommand]
        private void LogoutCommand()
        {
            _navigationService.LogOut();
        }
        #endregion
    }
}
