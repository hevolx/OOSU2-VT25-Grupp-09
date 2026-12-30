using System.Collections;
using System.Collections.Specialized;

namespace WebGUI.Shared
{
    /// <summary>
    /// Efterliknar hur WPF:s Selector (DataGrid, ListView) nollställer SelectedItem när
    /// ItemsSource byts ut eller när det markerade objektet försvinner ur samlingen
    /// (t.ex. vid Clear()). ViewModels från WPF förutsätter det beteendet.
    /// </summary>
    internal sealed class SelectionTracker
    {
        private IEnumerable? _items;
        private Action? _onSelectionLost;
        private Func<object?>? _getSelected;

        public void Track(IEnumerable? items, Func<object?> getSelected, Action onSelectionLost)
        {
            _getSelected = getSelected;
            _onSelectionLost = onSelectionLost;

            if (ReferenceEquals(items, _items))
            {
                return;
            }

            bool replaced = _items != null;
            Unsubscribe();
            _items = items;
            if (_items is INotifyCollectionChanged observable)
            {
                observable.CollectionChanged += OnCollectionChanged;
            }

            if (replaced && getSelected() != null)
            {
                onSelectionLost();
            }
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            object? selected = _getSelected?.Invoke();
            if (selected == null)
            {
                return;
            }

            bool lost = e.Action == NotifyCollectionChangedAction.Reset
                || (e.OldItems != null && e.OldItems.Contains(selected));
            if (lost)
            {
                _onSelectionLost?.Invoke();
            }
        }

        public void Unsubscribe()
        {
            if (_items is INotifyCollectionChanged observable)
            {
                observable.CollectionChanged -= OnCollectionChanged;
            }
        }
    }
}
