using System.Windows;

namespace MemberPresentation.View
{
    /// <summary>
    /// Interaction logic for MemberMenuView.xaml
    /// </summary>
    public partial class MemberMenuView : Window
    {
        public MemberMenuView()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Test");
        }
    }
}
