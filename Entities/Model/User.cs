namespace Entities.Model
{
    using CommunityToolkit.Mvvm.ComponentModel;

    namespace Entities.Model
    {
        public abstract partial class User : ObservableValidator
        {
            public required string FirstName;

            public required string LastName;

            public required string UserName;

            public required string Password;
        }
    }
}
