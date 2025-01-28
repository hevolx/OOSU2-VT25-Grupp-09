namespace Entities
{
    public class Coach : Person
    {
        public int coachID { get; set; }
        public string specialization { get; set; }
        private string password { get; set; }
        public Coach(int coachID, string firstName, string lastName, string specialization, string password)
            : base(firstName, lastName)
        {
            this.coachID = coachID;
            this.firstName = firstName;
            this.lastName = lastName;
            this.specialization = specialization;
            this.password = password;
        }
    }
}
