// Models/TruckStatusUserLog.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Truck_Status_System.Models
{
    [Table("T_TRUCK_STATUS_USER_LOG")]
    public class TruckStatusUserLog
    {
        [Key]
        [Column("SEQ_ID")] // ชื่อคอลัมน์ในฐานข้อมูล
        public int LogId { get; set; }

        [Column("USER_NO")]
        public string UserId { get; set; }

        [Column("EMAIL")]
        public string Email { get; set; }

        [Column("REGISTRATIONDATE")]
        public string Timestamp { get; set; }

        // คุณสามารถเพิ่ม properties อื่นๆ ตามคอลัมน์ในตารางของคุณ
    }
}