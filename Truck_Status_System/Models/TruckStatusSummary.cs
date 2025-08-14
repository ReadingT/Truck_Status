namespace Truck_Status_System.Models
{
    public class ShiftData
    {
        public string? SHIFT { get; set; }
        public int ONPROCESS { get; set; }
        public int FINISH { get; set; }
        public int DELAY { get; set; }
        public int TOTAL_TRUCK { get; set; }
    }

    public class ShiftStatusViewModel
    {
        public Dictionary<string, int> DayShiftStatus { get; set; }
        public Dictionary<string, int> NightShiftStatus { get; set; }
        public Dictionary<string, int> AllShiftStatus { get; set; }
    }
}
