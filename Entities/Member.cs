namespace Entities
{
    public class Member : Person
    {
        public int memberID { get; set; }
        public int dateOfBirth { get; set; }
        public int phoneNumber { get; set; }
        public string email { get; set; }
        public bool paymentStatus { get; set; }
        public Member(int memberID, string firstName, string lastName, int dateOfBirth, int phoneNumber, string email, bool paymentStatus) 
            : base(firstName, lastName)
        {
            this.memberID = memberID;
            this.firstName = firstName;
            this.lastName = lastName;
            this.dateOfBirth = dateOfBirth;
            this.phoneNumber = phoneNumber;
            this.email = email;
            this.paymentStatus = paymentStatus;
        }
    }
}