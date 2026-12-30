using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;

namespace CoachPresentation.ViewModel
{
    /// <summary>
    /// Registrering av coach, som bara finns i webbversionen. I WPF var knappen
    /// "Register" kopplad till en tom händelsehanterare. Klassen utökar den länkade
    /// LogInViewModel (partial) utan att ändra WPF-filen.
    /// </summary>
    public partial class LogInViewModel
    {
        [ObservableProperty]
        private bool isRegisterMode;

        [ObservableProperty]
        private Coach registerCoach = NewCoach();

        private static Coach NewCoach()
        {
            return new Coach
            {
                FirstName = string.Empty,
                LastName = string.Empty,
                UserName = string.Empty,
                Password = string.Empty,
                Specialization = string.Empty
            };
        }

        [RelayCommand]
        private void Register()
        {
            RegisterCoach = NewCoach();
            IsRegisterMode = true;
        }

        [RelayCommand]
        private void CancelRegister()
        {
            IsRegisterMode = false;
            RegisterCoach = NewCoach();
        }

        [RelayCommand]
        private void SaveRegister()
        {
            Coach coach = RegisterCoach;
            if (string.IsNullOrWhiteSpace(coach.FirstName) || string.IsNullOrWhiteSpace(coach.LastName) ||
                string.IsNullOrWhiteSpace(coach.UserName) || string.IsNullOrWhiteSpace(coach.Password) ||
                string.IsNullOrWhiteSpace(coach.Specialization))
            {
                _messageService.ShowErrorMessage("All fields except the profile picture are required.");
                return;
            }

            if (_dataLoaderService._coachController.GetAllCoaches().Any(c => c.UserName == coach.UserName.Trim()))
            {
                _messageService.ShowErrorMessage("That username is already taken.");
                return;
            }

            coach.FirstName = coach.FirstName.Trim();
            coach.LastName = coach.LastName.Trim();
            coach.UserName = coach.UserName.Trim();
            coach.Specialization = coach.Specialization.Trim();
            _dataLoaderService._coachController.AddCoach(coach);

            // Tillbaka till inloggningen med användarnamnet ifyllt
            UserName = coach.UserName;
            Password = string.Empty;
            IsRegisterMode = false;
            RegisterCoach = NewCoach();
        }

        [RelayCommand]
        private void UploadImage()
        {
            string? file = MemberPresentation.Services.FileDialogService.PendingFile;
            MemberPresentation.Services.FileDialogService.PendingFile = null;
            if (!string.IsNullOrEmpty(file))
            {
                RegisterCoach.UserPicture = file;
                OnPropertyChanged(nameof(RegisterCoach));
            }
        }
    }
}
