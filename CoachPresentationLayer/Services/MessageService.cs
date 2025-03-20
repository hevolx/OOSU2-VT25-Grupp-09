using System.Windows;

namespace CoachPresentation.Services
{
    public class MessageService : IMessageService
    {
        public void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        public void AddUser(string message)
        {
            MessageBox.Show(message, "Added", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
