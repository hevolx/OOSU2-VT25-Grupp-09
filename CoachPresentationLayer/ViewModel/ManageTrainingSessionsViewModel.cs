using Businesslayer;
using CoachPresentation.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using System.Collections.ObjectModel;

namespace CoachPresentation.ViewModel
{
    public partial class ManageTrainingSessionsViewModel : ViewModelBase
    {
        private readonly TrainingSessionController _trainingSessionController;
        private readonly CoachController _coachController;
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private ObservableCollection<TrainingSession> _trainingSessionList;

        [ObservableProperty]
        private TrainingSession _selectedTrainingSession;

        [ObservableProperty]
        private string _activityName;

        [ObservableProperty]
        private METValue _selectedIntensity;

        [ObservableProperty]
        private DateTime? _startDate;

        [ObservableProperty]
        private string _startTime;

        [ObservableProperty]
        private string _endTime;

        [ObservableProperty]
        private string _location;

        [ObservableProperty]
        private Coach _selectedCoach;

        [ObservableProperty]
        private string _description;

        [ObservableProperty]
        private string _selectedFilterOption;

        public ObservableCollection<METValue> IntensityOptions { get; } = new ObservableCollection<METValue>(Enum.GetValues(typeof(METValue)).Cast<METValue>());
        public ObservableCollection<Coach> Coaches { get; private set; }
        public ObservableCollection<string> FilterOptions { get; } = new ObservableCollection<string> { "Daily", "Weekly", "Monthly" };

        public ManageTrainingSessionsViewModel()
        {
            _trainingSessionController = new TrainingSessionController();
            _coachController = new CoachController();
            _dataLoaderService = new DataLoaderService(null, null, null, _coachController, _trainingSessionController, null);
            _messageService = new MessageService();
            _navigationService = new NavigationService();

            LoadCoaches();
            LoadTrainingSessions();
        }

        private void LoadCoaches()
        {
            try
            {
                var coaches = _coachController.GetAllCoaches();
                Coaches = new ObservableCollection<Coach>(coaches);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error loading coaches: {ex.Message}");
            }
        }

        private void LoadTrainingSessions()
        {
            try
            {
                var sessions = _trainingSessionController.GetAllTrainingSessions();
                TrainingSessionList = new ObservableCollection<TrainingSession>(sessions);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error loading training sessions: {ex.Message}");
            }
        }

        partial void OnSelectedFilterOptionChanged(string value)
        {
            FilterTrainingSessions();
        }

        private void FilterTrainingSessions()
        {
            //if (string.IsNullOrEmpty(SelectedFilterOption)) return;

            IEnumerable<TrainingSession> filteredSessions = Enumerable.Empty<TrainingSession>();

            switch (SelectedFilterOption)
            {
                case "Daily":
                    filteredSessions = _trainingSessionController.GetTrainingSessionDaily();
                    break;
                case "Weekly":
                    filteredSessions = _trainingSessionController.GetTrainingSessionWeekly();
                    break;
                case "Monthly":
                    filteredSessions = _trainingSessionController.GetTrainingSessionMonthly();
                    break;
            }

            TrainingSessionList = new ObservableCollection<TrainingSession>(filteredSessions);
        }

        [RelayCommand]
        private void AddTrainingSession()
        {
            if (!ValidateInput()) return;

            TrainingSession trainingSession = new TrainingSession
            {
                ActivityName = ActivityName,
                Intensity = SelectedIntensity,
                StartDate = DateOnly.FromDateTime(StartDate.Value),
                StartTime = TimeOnly.Parse(StartTime),
                EndTime = TimeOnly.Parse(EndTime),
                Location = Location,
                CoachId = SelectedCoach.CoachId,
                Description = Description
            };

            _dataLoaderService.AddOrUpdateOrRemove(trainingSession);
            LoadTrainingSessions();
            ClearInputs();
        }

        [RelayCommand]
        private void UpdateTrainingSession()
        {
            if (SelectedTrainingSession == null)
            {
                _messageService.ShowErrorMessage("Please select a training session to update.");
                return;
            }

            if (!ValidateInput()) return;

            SelectedTrainingSession.ActivityName = ActivityName;
            SelectedTrainingSession.Intensity = SelectedIntensity;
            SelectedTrainingSession.StartDate = DateOnly.FromDateTime(StartDate.Value);
            SelectedTrainingSession.StartTime = TimeOnly.Parse(StartTime);
            SelectedTrainingSession.EndTime = TimeOnly.Parse(EndTime);
            SelectedTrainingSession.Location = Location;
            SelectedTrainingSession.CoachId = SelectedCoach.CoachId;
            SelectedTrainingSession.Description = Description;

            _dataLoaderService.AddOrUpdateOrRemove(SelectedTrainingSession, true);
            LoadTrainingSessions();
            ClearInputs();
        }

        [RelayCommand]
        private void RemoveTrainingSession()
        {
            if (SelectedTrainingSession == null)
            {
                _messageService.ShowErrorMessage("Please select a training session to remove.");
                return;
            }

            _dataLoaderService.AddOrUpdateOrRemove(SelectedTrainingSession, false, 1);
            LoadTrainingSessions();
        }

        [RelayCommand]
        private void ViewParticipants()
        {
            if (SelectedTrainingSession == null)
            {
                _messageService.ShowErrorMessage("Please select a training session to view participants.");
                return;
            }

            else
            {
                _navigationService.NavigateToParticipations(SelectedTrainingSession);
            }

        }


        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(ActivityName))
            {
                _messageService.ShowErrorMessage("Activity name is required.");
                return false;
            }
            if (SelectedIntensity == default)
            {
                _messageService.ShowErrorMessage("Please select an intensity.");
                return false;
            }
            if (!StartDate.HasValue)
            {
                _messageService.ShowErrorMessage("Please select a start date.");
                return false;
            }
            if (!TimeOnly.TryParse(StartTime, out _))
            {
                _messageService.ShowErrorMessage("Invalid start time format. Use HH:mm.");
                return false;
            }
            if (!TimeOnly.TryParse(EndTime, out _))
            {
                _messageService.ShowErrorMessage("Invalid end time format. Use HH:mm.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(Location))
            {
                _messageService.ShowErrorMessage("Location is required.");
                return false;
            }
            if (SelectedCoach == null)
            {
                _messageService.ShowErrorMessage("Please select a coach.");
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            ActivityName = string.Empty;
            SelectedIntensity = default;
            StartDate = null;
            StartTime = string.Empty;
            EndTime = string.Empty;
            Location = string.Empty;
            SelectedCoach = null;
            Description = string.Empty;
        }

        partial void OnSelectedTrainingSessionChanged(TrainingSession value)
        {
            if (value != null)
            {
                ActivityName = value.ActivityName;
                SelectedIntensity = value.Intensity;
                StartDate = value.StartDate.ToDateTime(TimeOnly.MinValue);
                StartTime = value.StartTime.ToString("HH:mm");
                EndTime = value.EndTime.ToString("HH:mm");
                Location = value.Location;
                SelectedCoach = Coaches.FirstOrDefault(c => c.CoachId == value.CoachId);
                Description = value.Description;
            }
        }
    }
}
