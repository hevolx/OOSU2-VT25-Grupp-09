namespace Entities
{
    public class Session
    {
        public int SessionId { get; set; }

        public int CoachId {  get; set; }
        public Coach Coach { get; set; }

        public int TrainingSessionId {  get; set; }
        public TrainingSession TrainingSession { get; set; }





    }
}
