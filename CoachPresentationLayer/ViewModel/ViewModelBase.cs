using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;

namespace CoachPresentation.ViewModel
{
    public abstract class ViewModelBase : ObservableObject
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string property) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
    }
}
