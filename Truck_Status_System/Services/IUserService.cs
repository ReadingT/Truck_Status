using System.Collections.Generic;
using Truck_Status_System.Models;

namespace Truck_Status_System.Services
{
    public interface IUserService
    {
        List<TruckStatusUserLog> GetAllUsers();
        TruckStatusUserLog GetUserById(int id);
        // คุณอาจมี Method อื่นๆ ที่เกี่ยวข้องกับการจัดการผู้ใช้
    }
}
