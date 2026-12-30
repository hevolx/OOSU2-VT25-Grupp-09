using System.Windows.Media.Imaging;

namespace MemberPresentation.Services
{
    /// <summary>
    /// Webbversion av MemberPresentationLayer/Services/FileDialogService.cs.
    /// Webbläsarens filväljare är asynkron, så vyn låter användaren välja filen först
    /// (via InputFile) och lägger dess adress i PendingFile. Därefter körs ViewModelns
    /// UploadImageCommand, som hämtar filen här precis som från OpenFileDialog i WPF.
    /// </summary>
    public class FileDialogService : IFileDialogService
    {
        public static string? PendingFile { get; set; }

        public string OpenFileDialog(string filter, string title)
        {
            string? file = PendingFile;
            PendingFile = null;
            return file;
        }

        public BitmapImage LoadImage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return null;
            }

            return new BitmapImage(new Uri(filePath));
        }
    }
}
