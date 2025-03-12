namespace Entities.Model
{
    using CommunityToolkit.Mvvm.ComponentModel;

    namespace Entities.Model
    {
        public abstract partial class User : ObservableValidator
        {
            [ObservableProperty]
            private string firstName;

            [ObservableProperty]
            private string lastName;

            [ObservableProperty]
            private string userName;

            [ObservableProperty]
            private string password;
        }
    }
}
