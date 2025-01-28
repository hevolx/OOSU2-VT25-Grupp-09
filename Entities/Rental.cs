namespace Entities
{
    public class Rental
    {
        public int rentID { get; set; }
        public Member memberID { get; set; }
        public Equipment inventoryID { get; set; }
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
    }
}