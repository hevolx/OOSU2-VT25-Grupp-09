using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentationLayer.View;


namespace MemberPresentationLayer.ViewModel
{
    public partial class LogInViewModel: ObservableObject
    {
        //private readonly MemberController _memberController;
        private readonly LogInController _logInController;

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
            _logInController = new LogInController();
            //_memberController = new MemberController(); // Temporär lösning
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

            User user = _logInController.AuthenticateUser(Username, Password);
            if (user is Member member)
            {
                Message = $"Välkommen, {member.FullName}!";
                WindowTitle = $"Inloggad som {member.UserName}";

                MemberMenuView memberMenuView = new MemberMenuView(member);
                memberMenuView.Show();
            }
            else
            {
                Message = "Fel användarnamn eller lösenord!";
            }
        }

        [RelayCommand]
        private void ShowMessage()
        {
            MessageBox.Show("Hej från ViewModel", "MVVM Demo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
