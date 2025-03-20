namespace Entities.Model
{
    namespace Entities.Model
    {
        public abstract partial class User
        {
            public required string FirstName { get; set; }

            public required string LastName { get; set; }

            public required string UserName { get; set; }

            public required string Password { get; set; }
            public string? UserPicture { get; set; }
        }
    }
}
