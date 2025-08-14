using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Truck_Status_System.Models
{
    [Table("t_truck_status_user_log")] 
    public class User
    {
        [Key]
        public int LogId { get; set; } // หรือ Key หลักอื่นๆ ของตาราง Userช
        public string USER_NO { get; set; }
        public string Password { get; set; }
        public string EMAIL { get; set; }
        // คุณอาจมีฟิลด์อื่นๆ เช่น Email, Role, ฯลฯ
    }
}