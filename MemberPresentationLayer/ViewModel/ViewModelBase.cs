using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;

namespace MemberPresentation.ViewModel
{
    /// <summary>
    /// Är en basklass för alla viewmodels och ger stöd för att hantera propertychanged event.
    /// </summary>
    public class ViewModelBase : ObservableObject
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string property) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
    }
}
