namespace Entities
{
    public class Participation
    {
        public int participationID { get; set; }
        public Member memberID { get; set; }
        public TrainingPass passID { get; set; }
    }
}