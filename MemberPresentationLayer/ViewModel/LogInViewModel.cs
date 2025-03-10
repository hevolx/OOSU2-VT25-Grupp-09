using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MemberPresentationLayer.ViewModel
{
    public partial class LogInViewModel: ObservableObject
    {
        private readonly MemberController _memberController;

        [ObservableProperty]
        private string windowTitle;

        [ObservableProperty]
        private string username;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private string message;

        public LogInViewModel()
        {
            _memberController = new MemberController(); // Temporär lösning
            WindowTitle = "Logga in";
        }

        [RelayCommand]
        private void Login()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                Message = "Vänligen fyll i både användarnamn och lösenord.";
                return;
            }

            var member = _memberController.Login(Username, Password);
            if (member != null)
            {
                Message = $"Välkommen, {member.FullName}!";
                WindowTitle = $"Inloggad som {member.UserName}";
                // Inspirerat av din tidigare kod: Öppna en ny vy här om så önskas
                // MemberMenuView memberMenuView = new MemberMenuView(member);
                // memberMenuView.ShowDialog();
            }
            else
            {
                Message = "Fel användarnamn eller lösenord.";
            }
        }

        [RelayCommand]
        private void ShowMessage()
        {
            MessageBox.Show("Hej från ViewModel", "MVVM Demo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
