namespace Entities
{
    public class Session
    {
        public int SessionId { get; set; }
        public int TrainingPassId { get; set; }
        public int CoachId { get; set; }
        public TrainingPass TrainingPass { get; set; }
        public Coach Coach { get; set; }
    }
}
