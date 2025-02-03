namespace Entities
{
    public class Coach
    {
        public int CoachId { get; set; }
        public string FirstName { get; set; }// Implement firstName
        public string LastName { get; set; } // Implement lastName thru inheritance
        public string Password { get; set; }
        public string Specialization { get; set; }
        public ICollection<Session> Sessions { get; set; } // Join property
    }
}
