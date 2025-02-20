using System.Windows;
using System.Windows.Controls;

namespace Presentationlayer.View.UserControls
{
    /// <summary>
    /// Interaction logic for UserInputBox.xaml
    /// </summary>
    public partial class UserInputBox : UserControl
    {


        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(UserInputBox), new PropertyMetadata(string.Empty));


        public UserInputBox()
        {
            InitializeComponent();
        }
    }
}
