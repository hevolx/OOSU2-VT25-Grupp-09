using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemberPresentationLayer.ViewModel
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
