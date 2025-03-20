using System.Windows.Media.Imaging;

namespace MemberPresentation.Services
{
    public interface IFileDialogService
    {
        string OpenFileDialog(string filter, string title);
        BitmapImage LoadImage(string filePath);
    }
}