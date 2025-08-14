namespace Truck_Status_System.Models
{
    public class OverallStatusInfo
    {
        public DateTime UpdatedDate { get; set; }
        public TimeSpan UpdatedTime { get; set; }
        //public TruckStatusSummary DayShiftStatus { get; set; }
        //public TruckStatusSummary NightShiftStatus { get; set; }
        //public TruckStatusSummary AllDayStatus { get; set; }
        public List<DeliveryDelayInfo> DelayDetails { get; set; }
        // อาจมี Properties อื่นๆ สำหรับข้อมูล Chart ในอนาคต
    }
}
