using System.Windows;

namespace CoachPresentation.Services
{
    /// <summary>
    /// Webbversion av CoachPresentationLayer/Services/MessageService.cs.
    /// Meddelanderutor visas bara när något går fel.
    /// </summary>
    public class MessageService : IMessageService
    {
        public void ShowSuccessMessage(string message)
        {
        }

        public void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void AddUser(string message)
        {
        }
    }
}
