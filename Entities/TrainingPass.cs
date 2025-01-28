namespace Entities
{
    public class TrainingPass
    {
        public int passID { get; set; }
        public string activityName { get; set; }
        public DateTime startDate { get; set; }
        public DateTime edndDate { get; set; }
        public string location { get; set; }
        public Coach coachID { get; set; }
        public TrainingPass(int passID, string activityName, DateTime startDate, DateTime endDate, string location, Coach coachID)
        {
            this.passID = passID;
            this.activityName = activityName;
            this.startDate = startDate;
            this.endDate = endDate;
            this.location = location;
            this.coachID = coachID;
        }
    }
}
