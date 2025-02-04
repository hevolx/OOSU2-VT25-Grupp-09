namespace Entities
{
    public class Coach : Person
    {
        public int CoachId { get; set; }     
        public string Specialization { get; set; }
        public ICollection<Session> Sessions { get; set; } // Join property
    }
}
