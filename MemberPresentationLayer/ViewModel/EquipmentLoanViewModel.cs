using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentation.Services;
using System.Collections.ObjectModel;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// ViewModel for listing training sessions.
    /// </summary>
    public partial class EquipmentLoanViewModel : NavigationViewModel
    {
        #region "Controllers"
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly EquipmentLoanController _equipmentLoanController;
        private readonly EquipmentController _equipmentController;
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private Member _currentMember;

        [ObservableProperty]
        private ObservableCollection<EquipmentLoan> _equipmentLoans;

        /// <summary>
        /// Collection of training sessions.
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Equipment> _equipments;

        /// <summary>
        /// The selected training session.
        /// </summary>
        [ObservableProperty]
        private Equipment _selectedEquipment;

        [ObservableProperty]
        private EquipmentLoan _selectedEquipmentLoan;

        [ObservableProperty]
        private DateTime? _startTime;

        [ObservableProperty]
        private DateTime? _endTime;
        #endregion

        #region "Constrcuctor"
        /// <summary>
        /// Initializes a new instance of the <see cref="ListTrainingSessionViewModel"/> class.
        /// </summary>
        public EquipmentLoanViewModel()
        {
            _navigationService = new NavigationService();
            _messageService = new MessageService();
            _equipmentLoanController = new EquipmentLoanController();
            _equipmentController = new EquipmentController();
            _dataLoaderService = new DataLoaderService(_equipmentController, null, _equipmentLoanController, null, null, null);
            EquipmentLoans = new ObservableCollection<EquipmentLoan>(); // Initialize empty
            Equipments = new ObservableCollection<Equipment>(); // Initialize empty
            CurrentMember = SessionManagerService.Instance.CurrentUser as Member;

            LoadEquipments();
            LoadEquipmentLoans();
        }

        #endregion

        #region "Helper Methods"
        /// <summary>
        /// Loads the training sessions from the controller.
        /// </summary>
        private void LoadEquipments()
        {
            Equipments.Clear();
            IEnumerable<Equipment> equipments = _equipmentController.GetAllEquipment();
            foreach (Equipment equipment in equipments)
            {
                Equipments.Add(equipment);
            }
        }

        /// <summary>
        /// Loads the training sessions from the controller.
        /// </summary>
        private void LoadEquipmentLoans()
        {
            EquipmentLoans.Clear();
            IEnumerable<EquipmentLoan> equipmentLoans = _equipmentLoanController.GetAllEquipmentLoan(CurrentMember);
            foreach (EquipmentLoan equipmentloan in equipmentLoans)
            {
                EquipmentLoans.Add(equipmentloan);
            }

        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }

        #region "Add equipment loan"

        /// <summary>
        /// Metod som körs när det finns datum ifyllt och användare har valt en utrustning.
        /// Skapar en ny "EquipmentLoan" instans och läggs til lgenom dataloader-metoden
        /// </summary>
        [RelayCommand]
        private void AddEquipmentLoan()
        {
            if (StartTime.HasValue && EndTime.HasValue && SelectedEquipment != null)
            {
                // Kontrollera att EndTime är senare än StartTime
                if (EndTime.Value <= StartTime.Value)
                {
                    _messageService.ShowErrorMessage("End time must be later than start time.");
                    return; // Avbryter om valideringen misslyckas
                }

                EquipmentLoan equipmentLoan = new EquipmentLoan
                {
                    StartTime = StartTime.Value,
                    EndTime = EndTime.Value,
                    EquipmentId = SelectedEquipment.EquipmentId,
                    MemberId = _currentMember.MemberId,
                };

                _dataLoaderService.AddOrUpdateOrRemove(equipmentLoan);
            }
            else
            {
                _messageService.ShowErrorMessage("Please select a start time and an end time");
            }
            LoadEquipmentLoans();
        }
        #endregion


        #region "Remove equipment loan"
        [RelayCommand]
        private void RemoveEquipmentLoan()
        {
            if (SelectedEquipmentLoan != null)
            {
                _dataLoaderService.AddOrUpdateOrRemove(SelectedEquipmentLoan, false, 1);
            }
            else
            {
                _messageService.ShowErrorMessage("Please select an equipment loan to check out.");
            }
            LoadEquipmentLoans();
        }
        #endregion
        #endregion
    }
}
