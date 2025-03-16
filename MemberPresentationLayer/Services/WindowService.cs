using System.Windows;

namespace MemberPresentationLayer.Services
{
    public class WindowService : IWindowService
    {
        public void CloseWindow()
        {
            Application.Current.MainWindow.Close();
        }
    }
}
