namespace Entities
{
    public class Session
    {
        public int SessionId { get; set; }
        public int TrainingPassId { get; set; }
        public virtual TrainingPass TrainingPass { get; set; }
        public int CoachId { get; set; }
        public virtual Coach Coach { get; set; }
    }
}
