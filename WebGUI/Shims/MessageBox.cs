using WebGUI;

// Webbmotsvarighet till WPF:s System.Windows.MessageBox, så att
// MessageService och DataLoaderService från WPF-projekten kan länkas in oförändrade.
namespace System.Windows
{
    public enum MessageBoxButton
    {
        OK = 0,
        OKCancel = 1,
        YesNoCancel = 3,
        YesNo = 4
    }

    public enum MessageBoxImage
    {
        None = 0,
        Error = 16,
        Question = 32,
        Warning = 48,
        Information = 64
    }

    public static class MessageBox
    {
        public static void Show(string messageBoxText)
        {
            Show(messageBoxText, "", MessageBoxButton.OK, MessageBoxImage.None);
        }

        public static void Show(string messageBoxText, string caption)
        {
            Show(messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.None);
        }

        public static void Show(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon)
        {
            MessageBoxService.Instance.Show(messageBoxText, caption, icon);
        }
    }
}
