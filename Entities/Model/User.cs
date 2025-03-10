namespace Entities.Model
{
    public abstract class User
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        //public enum UserType
        //{
        //    Admin,
        //    Coach,
        //    Member
        //}
        // Detta var ett förslag på hur vi skulle kunna göra det. Det blir som en diskriminator och följer TPH-strategi
    }
}
