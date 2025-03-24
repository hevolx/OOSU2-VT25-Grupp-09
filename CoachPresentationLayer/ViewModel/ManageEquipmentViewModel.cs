using Businesslayer;
using CoachPresentation.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using System.Collections.ObjectModel;


namespace CoachPresentation.ViewModel
{
    public partial class ManageEquipmentViewModel : ViewModelBase
    {
        #region "Controller and Services"
        // Controller
        private readonly EquipmentController _equipmentController;

        // Services
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        // ObservableCollection är en generisk lista som kan notifiera vyn när en ny item läggs till eller tas bort.
        private ObservableCollection<Equipment> _equipmentList;

        [ObservableProperty]
        private Equipment _selectedEquipment;

        [ObservableProperty]
        private string _equipmentName;

        [ObservableProperty]
        private string _selectedCategory;

        [ObservableProperty]
        private string _selectedCondition;

        [ObservableProperty]
        private string _quantity;

        [ObservableProperty]
        private string _selectedFilter;
        #endregion

        #region "Fördefinierade listor"
        public ObservableCollection<string> Categories { get; } = new ObservableCollection<string> { "Fotboll", "Handboll", "Ishockey" };
        public ObservableCollection<string> EquipmentConditions { get; } = new ObservableCollection<string> { "Ny", "Använd", "Trasig", "Saknad" };
        public ObservableCollection<string> ViewReports { get; } = new ObservableCollection<string> { "Alla", "Trasig", "Saknad", "Använd", "Ny" };
        #endregion

        #region "Constructor"
        public ManageEquipmentViewModel()
        {
            // Controller
            _equipmentController = new EquipmentController();

            // Services
            _messageService = new MessageService();
            _navigationService = new NavigationService();

            // Instansiera collections
            _dataLoaderService = new DataLoaderService(_equipmentController, null, null, null, null, null);


            // Sätter filtret till att ladda all utrustning vid start (vilket gör att vi inte behöver implementera en "LoadEquipment" metod)
            SelectedFilter = "Alla";
        }
        #endregion

        #region "Helper methods"
        /// <summary>
        /// En metod som anropas automatiskt när filtervärdet ändras i användargränssnittet.
        /// Om det nya filtervärdet inte är tomt eller null, uppdaterar utrustningslistan 
        /// genom att anropa FilterEquipment-metoden.
        /// </summary>
        partial void OnSelectedFilterChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                FilterEquipment();
            }
        }

        private void FilterEquipment()
        {
            try
            {
                IEnumerable<Equipment> equipment;
                switch (SelectedFilter)
                {
                    case "Alla":
                        equipment = _equipmentController.GetAllEquipment();
                        break;
                    case "Trasig":
                        equipment = _equipmentController.GetBrokenEquipment();
                        break;
                    case "Saknad":
                        equipment = _equipmentController.GetUnavailableEquipment();
                        break;
                    case "Ny":
                        equipment = _equipmentController.GetNewEquipment();
                        break;
                    case "Använd":
                        equipment = _equipmentController.GetUsedEquipment();
                        break;
                    default:
                        equipment = _equipmentController.GetAllEquipment();
                        break;
                }
                EquipmentList = new ObservableCollection<Equipment>(equipment);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error loading equipment: {ex.Message}");
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(EquipmentName))
            {
                _messageService.ShowErrorMessage("Equipment name is required.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(SelectedCategory))
            {
                _messageService.ShowErrorMessage("Category is required.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(SelectedCondition))
            {
                _messageService.ShowErrorMessage("Condition is required.");
                return false;
            }
            if (!Quantity.All(char.IsDigit))
            {
                _messageService.ShowErrorMessage("Quantity must be a number.");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Hantera ändringar av det valda utrustningen
        /// </summary>
        /// <param name="value">Den nya utrustningen som valts, eller null om inget är valt</param>
        partial void OnSelectedEquipmentChanged(Equipment value)
        {
            if (value != null)
            {
                EquipmentName = value.EquipmentName;
                SelectedCategory = value.Category;
                SelectedCondition = value.EquipmentCondition;
                Quantity = value.Quantity.ToString();
            }
            else
            {
                _messageService.ShowErrorMessage("Please select an equipment to update.");
            }
        }

        /// <summary>
        /// Återställer alla inmatningsfält till tomma strängar.
        /// </summary>
        private void ClearInputs()
        {
            EquipmentName = string.Empty;
            SelectedCategory = null;
            SelectedCondition = null;
            Quantity = string.Empty;
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void AddEquipment()
        {
            if (!ValidateInput()) return;

            int quantity = int.Parse(Quantity);
            Equipment existingEquipment = _equipmentController.GetEquipmentByNameAndCategory(EquipmentName, SelectedCategory, SelectedCondition);

            if (existingEquipment != null)
            {
                existingEquipment.Quantity += quantity;
                _equipmentController.UpdateEquipmentWhenAdding(existingEquipment);
            }
            else
            {
                Equipment equipment = new Equipment
                {
                    EquipmentName = EquipmentName,
                    Category = SelectedCategory,
                    EquipmentCondition = SelectedCondition,
                    Quantity = quantity
                };
                _dataLoaderService.AddOrUpdateOrRemove(equipment);
            }

            // FilterEquipment() kallas på så att all utrustning visas när vi lagt till ett equipment
            FilterEquipment();
            ClearInputs();
        }

        [RelayCommand]
        private void UpdateEquipment()
        {
            if (SelectedEquipment == null)
            {
                _messageService.ShowErrorMessage("Please select an equipment to update.");
                return;
            }

            if (!ValidateInput()) return;

            SelectedEquipment.EquipmentName = EquipmentName;
            SelectedEquipment.Category = SelectedCategory;
            SelectedEquipment.EquipmentCondition = SelectedCondition;
            SelectedEquipment.Quantity = int.Parse(Quantity);

            // Använder metoden AddOrUpdateOrRemove för att uppdatera utrustningen. Genom att skicka med true som sista parameter
            _dataLoaderService.AddOrUpdateOrRemove(SelectedEquipment, true);
            FilterEquipment();
            ClearInputs();
        }

        [RelayCommand]
        private void RemoveEquipment()
        {
            if (SelectedEquipment == null)
            {
                _messageService.ShowErrorMessage("Please select an equipment to remove.");
                return;
            }

            // Använder metoden AddOrUpdateOrRemove för att ta bort utrustningen.
            // Genom att skicka att sätta false på mitten parameter (update) och 1 som sista parameter (remove)
            _dataLoaderService.AddOrUpdateOrRemove(SelectedEquipment, false, 1);
            FilterEquipment();
        }


        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }
        #endregion
    }
}

