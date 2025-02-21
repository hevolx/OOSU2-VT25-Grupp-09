using System.Windows.Controls;

namespace Presentationlayer
{
    public static class DataLoaderService
    {
        /// <summary>
        /// Operation för att ladda in data i datagriden
        /// </summary>
        /// <typeparam name="T">Typen av data som ska laddas</typeparam>
        /// <param name="getData">Funktion som hämtar data</param>
        /// <param name="dataGrid">DataGrid där data ska visas</param>
        public static void LoadData<T>(Func<IEnumerable<T>> getData, DataGrid dataGrid)
        {
            var data = getData();
            dataGrid.ItemsSource = data.ToList();
        }
        public static void LoadData<T>(Func<IEnumerable<T>> getData, ComboBox comboBox)
        {
            var data = getData();
            comboBox.ItemsSource = data.ToList();
        }
    }
}
