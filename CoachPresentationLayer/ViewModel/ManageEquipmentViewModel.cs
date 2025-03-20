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
        private readonly EquipmentController _equipmentController;
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;


        // Observable collections och egenskaper
        [ObservableProperty]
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

        // Fördefinierade listor
        public ObservableCollection<string> Categories { get; } = new ObservableCollection<string> { "Fotboll", "Handboll", "Ishockey" };
        public ObservableCollection<string> EquipmentConditions { get; } = new ObservableCollection<string> { "Ny", "Använd", "Trasig", "Saknad" };
        public ObservableCollection<string> ViewReports { get; } = new ObservableCollection<string> { "Alla", "Trasig", "Saknad", "Använd", "Ny" };

        public ManageEquipmentViewModel()
        {
            _equipmentController = new EquipmentController();
            _dataLoaderService = new DataLoaderService(_equipmentController, null, null, null, null, null);
            _messageService = new MessageService();
            _navigationService = new NavigationService();
            SelectedFilter = "Alla";
            // Ladda initial data

        }
        partial void OnSelectedFilterChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                LoadEquipment(); // Filtrera när SelectedFilter ändras
            }
        }

        private void LoadEquipment()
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

        [RelayCommand]
        private void AddEquipment()
        {
            if (!ValidateInput()) return;

            int quantity = int.Parse(Quantity);
            var existingEquipment = _equipmentController.GetEquipmentByNameAndCategory(EquipmentName, SelectedCategory, SelectedCondition);

            if (existingEquipment != null)
            {
                existingEquipment.Quantity += quantity;
                _equipmentController.UpdateEquipmentWhenAdding(existingEquipment);
            }
            else
            {
                var equipment = new Equipment
                {
                    EquipmentName = EquipmentName,
                    Category = SelectedCategory,
                    EquipmentCondition = SelectedCondition,
                    Quantity = quantity
                };
                _dataLoaderService.AddOrUpdateOrRemove(equipment);
            }

            LoadEquipment(); //Så all utrustning visas när vi lagt till ett equipment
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

            _dataLoaderService.AddOrUpdateOrRemove(SelectedEquipment, true);
            LoadEquipment();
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

            _dataLoaderService.AddOrUpdateOrRemove(SelectedEquipment, false, 1);
            LoadEquipment();
        }


        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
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
            if (!int.TryParse(Quantity, out _))
            {
                _messageService.ShowErrorMessage("Quantity must be a number.");
                return false;
            }
            return true;
        }
        partial void OnSelectedEquipmentChanged(Equipment value)
        {
            if (value != null)
            {
                EquipmentName = value.EquipmentName;
                SelectedCategory = value.Category;
                SelectedCondition = value.EquipmentCondition;
                Quantity = value.Quantity.ToString();
            }
        }
        private void ClearInputs()
        {
            EquipmentName = string.Empty;
            SelectedCategory = null;
            SelectedCondition = null;
            Quantity = string.Empty;
        }
    }
}

