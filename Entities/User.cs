namespace Entities
{
    public abstract class User
    {
        //public int UserId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        // public enum UserType
        // Detta var ett förslag på hur vi skulle kunna göra det. Det blir som en diskriminator och följer TPH-strategi
    }
}
