using System.ComponentModel;
using Microsoft.AspNetCore.Components;

namespace WebGUI.Shared
{
    /// <summary>
    /// Basklass för sidor som motsvarar ett WPF-fönster. ViewModel skapas när sidan
    /// öppnas, precis som &lt;Window.DataContext&gt; i XAML, och vyn ritas om när
    /// ViewModel meddelar PropertyChanged.
    /// </summary>
    public abstract class WpfView<TViewModel> : ComponentBase, IDisposable
        where TViewModel : class, INotifyPropertyChanged, new()
    {
        [Inject] protected NavigationManager Navigation { get; set; } = default!;

        protected TViewModel Vm { get; private set; } = default!;

        protected bool HasViewModel => Vm != null;

        /// <summary>
        /// Om sidan öppnas direkt via adressen (t.ex. efter omladdning) saknas den
        /// inloggade användaren eller det valda träningspasset. Då skickas man hit i stället.
        /// </summary>
        protected virtual string? RedirectIfNotReady => null;

        protected override void OnInitialized()
        {
            string? redirect = RedirectIfNotReady;
            if (redirect != null)
            {
                Navigation.NavigateTo(redirect, replace: true);
                return;
            }

            Vm = new TViewModel();
            // Via gränssnittet, eftersom ViewModelBase döljer ObservableObjects event
            ((INotifyPropertyChanged)Vm).PropertyChanged += OnViewModelChanged;
        }

        private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
        {
            InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            if (Vm != null)
            {
                ((INotifyPropertyChanged)Vm).PropertyChanged -= OnViewModelChanged;
            }
        }
    }
}
