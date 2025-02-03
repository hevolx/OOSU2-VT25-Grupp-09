namespace Entities
{
    public class TrainingSession
    {
        public int TrainingSessionId { get; set; }
        public string ActivityName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Location { get; set; }

        public ICollection<Session> Sessions { get; set; } // Join property
        public ICollection<Participation> Participations { get; set; }

    }
}
