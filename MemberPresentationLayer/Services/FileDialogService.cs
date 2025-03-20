using Microsoft.Win32;
using System.IO;
using System.Windows.Media.Imaging;

namespace MemberPresentation.Services
{
    public class FileDialogService : IFileDialogService
    {
        public string OpenFileDialog(string filter, string title)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = filter,
                Title = title
            };

            bool? result = openFileDialog.ShowDialog();
            return result == true ? openFileDialog.FileName : null;
        }

        public BitmapImage LoadImage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return null;
            }

            return new BitmapImage(new Uri(filePath));
        }
    }
}