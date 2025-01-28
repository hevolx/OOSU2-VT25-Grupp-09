namespace Entities
{
    public class ClubAdministrator : Person
    {
        public int adminID { get; set; }
        private string password { get; set; }
        public ClubAdministrator(int adminID, string firstName, string lastName, string password)
            : base(firstName, lastName)
        {
            this.adminID = adminID;
            this.firstName = firstName;
            this.lastName = lastName;
            this.password = password;
        }
    }
}