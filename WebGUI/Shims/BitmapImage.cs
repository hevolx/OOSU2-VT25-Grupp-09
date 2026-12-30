// Webbmotsvarighet till WPF:s BitmapImage. I webbläsaren räcker det att
// komma ihåg bildens adress, som sedan används som src på ett <img>.
namespace System.Windows.Media.Imaging
{
    public class BitmapImage
    {
        public BitmapImage(Uri uriSource)
        {
            UriSource = uriSource;
        }

        public Uri UriSource { get; }

        public override string ToString()
        {
            return UriSource.OriginalString;
        }
    }
}
