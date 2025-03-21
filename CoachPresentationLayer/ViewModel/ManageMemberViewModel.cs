using Businesslayer;
using CoachPresentation.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using System.Collections.ObjectModel;

namespace CoachPresentation.ViewModel
{
    public partial class ManageMemberViewModel : ViewModelBase
    {
        #region "Controller and Services"
        // Controller
        private readonly MemberController _memberController;

        // Services
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private ObservableCollection<Member> _members;

        [ObservableProperty]
        private Member _selectedMember;

        [ObservableProperty]
        private string _firstName;

        [ObservableProperty]
        private string _lastName;

        [ObservableProperty]
        private string _userName;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private DateTime? _dateOfBirth;

        [ObservableProperty]
        private string _phoneNumber;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _weight;

        [ObservableProperty]
        private bool _paymentStatus;

        [ObservableProperty]
        private string _selectedFilterOption;
        #endregion

        #region "Constructor"
        public ManageMemberViewModel()
        {
            // Controller
            _memberController = new MemberController();
            // Initialize MemberList
            MemberList = new ObservableCollection<Member>();
            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, null);

            

            // Initialize MemberList
            Members = new ObservableCollection<Member>();
            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, null);

            // Services
            _messageService = new MessageService();
            _navigationService = new NavigationService();

            // Metod för att ladda data vid start
            LoadMembers();
        }
        #endregion

        #region "Helper methods"
        private void LoadMembers()
        {
            Members.Clear();
            IEnumerable<Member> members = _memberController.GetAllMembers();
            foreach (Member member in members)
            {
                Members.Add(member);
            }
        }

        private bool ValidateInput(bool isUpdate)
        {
            if (string.IsNullOrWhiteSpace(FirstName) || !FirstName.All(char.IsLetter))
            {
                _messageService.ShowErrorMessage("First name is required and must contain only letters.");
                return false;
            }

            // Kontrollera att LastName bara innehåller bokstäver
            if (string.IsNullOrWhiteSpace(LastName) || !LastName.All(char.IsLetter))
            {
                _messageService.ShowErrorMessage("Last name is required and must contain only letters.");
                return false;
            }

            // Kontrollera att UserName inte är tomt
            if (string.IsNullOrWhiteSpace(UserName))
            {
                _messageService.ShowErrorMessage("Username is required.");
                return false;
            }

            // Kontrollera Password vid ny medlem
            if (!isUpdate && string.IsNullOrWhiteSpace(Password))
            {
                _messageService.ShowErrorMessage("Password is required.");
                return false;
            }

            // Kontrollera att DateOfBirth är valt
            if (!DateOfBirth.HasValue)
            {
                _messageService.ShowErrorMessage("Please select a date of birth.");
                return false;
            }

            // Kontrollera att PhoneNumber bara innehåller siffror
            if (string.IsNullOrWhiteSpace(PhoneNumber))
            {
                _messageService.ShowErrorMessage("Phone number is required and must contain only numbers.");
                return false;
            }

            // Kontrollera att Email innehåller "@"
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
            {
                _messageService.ShowErrorMessage("Email is required and must contain an '@' symbol.");
                return false;
            }

            // Kontrollera att Weight är ett giltigt nummer
            if (!double.TryParse(Weight, out double parsedWeight))
            {
                _messageService.ShowErrorMessage("Weight must be a number.");
                return false;
            }

            return true; // Alla valideringar passerade
        }
        private void ClearInputs()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            UserName = string.Empty;
            Password = string.Empty;
            DateOfBirth = null;
            PhoneNumber = string.Empty;
            Email = string.Empty;
            Weight = string.Empty;
            PaymentStatus = false;
        }

        // Hantera PasswordBox-bindning manuellt
        partial void OnSelectedMemberChanged(Member value)
        {
            if (value != null)
            {
                FirstName = value.FirstName;
                LastName = value.LastName;
                UserName = value.UserName;
                Password = value.Password; //Password hanteras istället i code-behind
                DateOfBirth = value.DateOfBirth;
                PhoneNumber = value.PhoneNumber;
                Email = value.Email;
                Weight = value.Weight.ToString();
                PaymentStatus = value.PaymentStatus;


            }
        }
        partial void OnSelectedFilterOptionChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                FilterMembers();
            }
        }
        private void FilterMembers()
        {
            IEnumerable<Member> filteredMembers;

            switch (SelectedFilterOption)
            {
                case "Active":
                    filteredMembers = _memberController.GetActiveMembers();
                    break;
                case "Not active":
                    filteredMembers = _memberController.GetNonActiveMembers();
                    break;
                default:
                    filteredMembers = _memberController.GetAllMembers();
                    break;
            }

            Members = new ObservableCollection<Member>(filteredMembers);
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void AddMember()
        {
            /// <summary>
            /// Validerar inmatningen för att uppdatera en medlem. Om inmatningen inte är giltig, avslutas metoden.
            /// </summary>
            bool isInputValid = ValidateInput(true);
            if (!isInputValid)
            {
                return;
            }

            Member member = new Member
            {
                FirstName = FirstName,
                LastName = LastName,
                UserName = UserName,
                Password = Password,
                DateOfBirth = DateOfBirth.Value,
                PhoneNumber = PhoneNumber,
                Email = Email,
                PaymentStatus = PaymentStatus,
                Weight = double.Parse(Weight)
            };

            _dataLoaderService.AddOrUpdateOrRemove(member);
            LoadMembers();
            ClearInputs();
        }

        [RelayCommand]
        private void UpdateMember()
        {
            if (SelectedMember == null)
            {
                _messageService.ShowErrorMessage("Please select a member to update.");
                return;
            }

            // Se AddMember för kommentar
            bool isInputValid = ValidateInput(true);
            if (!isInputValid)
            {
                return;
            }

            SelectedMember.FirstName = FirstName;
            SelectedMember.LastName = LastName;
            SelectedMember.UserName = UserName;
            SelectedMember.Password = Password;
            SelectedMember.DateOfBirth = DateOfBirth.Value;
            SelectedMember.PhoneNumber = PhoneNumber;
            SelectedMember.Email = Email;
            SelectedMember.PaymentStatus = PaymentStatus;
            SelectedMember.Weight = double.Parse(Weight);

            _dataLoaderService.AddOrUpdateOrRemove(SelectedMember, true);
            LoadMembers();
            ClearInputs();
        }


        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }

        [RelayCommand]
        private void RemoveMember()
        {
            if (SelectedMember == null)
            {
                _messageService.ShowErrorMessage("Please select a member to remove.");
                return;
            }

            _dataLoaderService.AddOrUpdateOrRemove(SelectedMember, false, 1);
            LoadMembers();
        }

        #endregion
    }
}