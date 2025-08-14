namespace Truck_Status_System.Models
{
    public class DeliveryDelayInfo
    {
        public int ROW_NUM { get; set; }
        public string ROUTE_NAME { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public string ROUND_DELIVERY { get; set; }
        public string? REASON { get; set; }
        public string? EST_TM { get; set; }
        public string? ACT_TM { get; set; }
        public string STATUS { get; set; }
        public string? UP_BY { get; set; }
    }
}
