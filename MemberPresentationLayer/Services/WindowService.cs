using System.Windows;

namespace MemberPresentation.Services
{
    public class WindowService : IWindowService
    {
        public void CloseWindow()
        {
            Application.Current.MainWindow.Close();
        }
    }
}
