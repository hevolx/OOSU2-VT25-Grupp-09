using Businesslayer;
using Entities.Model;
using Presentationlayer.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace Presentationlayer.Views.CoachesView
{
    /// <summary>
    /// Interaction logic for ViewMember.xaml
    /// </summary>
    public partial class ManageMemberView : Window
    {       
        public ManageMemberView()
        {
            InitializeComponent();
            
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is ManageMemberViewModel viewModel)
            {
                viewModel.Password = ((PasswordBox)sender).Password;
            }
        }

    }
}
