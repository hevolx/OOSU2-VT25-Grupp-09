using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using Presentationlayer.Service;
using Presentationlayer.Views.CoachesView;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Presentationlayer.ViewModel
{
    public partial class ManageMemberViewModel : ViewModelBase
    {
        private readonly MemberController _memberController;
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;

        [ObservableProperty]
        private ObservableCollection<Member> _memberList;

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

        public ManageMemberViewModel()
        {
            _memberController = new MemberController();
            _dataLoaderService = new DataLoaderService(null, _memberController, null, null, null, null);
            _messageService = new MessageService();
            LoadMembers(); // Ladda initial data
        }

        private void LoadMembers(bool activeOnly = false)
        {
            try
            {
                var members = activeOnly ? _memberController.GetActiveMembers() : _memberController.GetAllMembers();
                MemberList = new ObservableCollection<Member>(members);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Error loading members: {ex.Message}");
            }
        }

        [RelayCommand]
        private void AddMember()
        {
            if (!ValidateInput(isUpdate: false)) return;

            var member = new Member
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

            if (!ValidateInput(isUpdate: true)) return;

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

        [RelayCommand]
        private void ViewActiveMembers()
        {
            LoadMembers(true); // Ladda bara aktiva medlemmar
        }

        private bool ValidateInput(bool isUpdate)
        {
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                _messageService.ShowErrorMessage("First name is required.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(LastName))
            {
                _messageService.ShowErrorMessage("Last name is required.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(UserName))
            {
                _messageService.ShowErrorMessage("Username is required.");
                return false;
            }
            if (!isUpdate && string.IsNullOrWhiteSpace(Password))
            {
                _messageService.ShowErrorMessage("Password is required.");
                return false;
            }
            if (!DateOfBirth.HasValue)
            {
                _messageService.ShowErrorMessage("Please select a date of birth.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(PhoneNumber))
            {
                _messageService.ShowErrorMessage("Phone number is required.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(Email))
            {
                _messageService.ShowErrorMessage("Email is required.");
                return false;
            }
            if (!double.TryParse(Weight, out _))
            {
                _messageService.ShowErrorMessage("Weight must be a number.");
                return false;
            }
            return true;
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
    }
}
