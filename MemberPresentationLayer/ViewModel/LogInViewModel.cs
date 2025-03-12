using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Businesslayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using MemberPresentationLayer.View;


namespace MemberPresentationLayer.ViewModel
{
    public partial class LogInViewModel: ViewModelBase
    {
        private Member member;
        public ICommand LoginCommand { get; }

        public LogInViewModel()
        {
            // Initiera member med alla required properties
            member = new Member
            {
                UserName = string.Empty,
                Password = string.Empty,
                FirstName = string.Empty,
                LastName = string.Empty,
                PhoneNumber = string.Empty,
                Email = string.Empty
            };
            LoginCommand = new MemberPresentationLayer.Commands.RelayCommand(parameter => LogIn(parameter));
        }
        [ObservableProperty]
        private string userName;

        [ObservableProperty]
        public string password;
        

        private void LogIn(object parameter)
        {
            string username = parameter as string;
            MessageBox.Show($"Logged in successfully as {username}");
        }
    }
}
