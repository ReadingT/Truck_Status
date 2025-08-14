using System.ComponentModel.DataAnnotations;

namespace Truck_Status_System.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "กรุณากรอกชื่อผู้ใช้")]
        [Display(Name = "ชื่อผู้ใช้")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "กรุณากรอกรหัสผ่าน")]
        [DataType(DataType.Password)]
        [Display(Name = "รหัสผ่าน")]
        public string? Password { get; set; }

        [Display(Name = "จดจำฉัน")]
        public bool RememberMe { get; set; }
    }
}