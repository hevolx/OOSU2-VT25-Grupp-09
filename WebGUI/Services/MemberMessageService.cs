using System.Windows;

namespace MemberPresentation.Services
{
    /// <summary>
    /// Webbversion av MemberPresentationLayer/Services/MessageService.cs.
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

        public void MemberAlreadyBookedMessage(string message)
        {
            MessageBox.Show(message, "Booking Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void MemberNotBookedMessage(string message)
        {
            MessageBox.Show(message, "Booking Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
