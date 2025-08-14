using System;
using System.Collections.Generic;
using System.Linq;
using Truck_Status_System.Data;
using Truck_Status_System.Models;

namespace Truck_Status_System.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _dbContext; // สมมติว่าคุณมี DbContext

        public UserService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<TruckStatusUserLog> GetAllUsers()
        {
            return _dbContext.TruckStatusUserLogs.ToList(); // ดึงข้อมูลผู้ใช้ทั้งหมดจากฐานข้อมูล
        }

        public TruckStatusUserLog GetUserById(int id)
        {
            return _dbContext.TruckStatusUserLogs.FirstOrDefault(u => u.LogId == id); // ดึงข้อมูลผู้ใช้ตาม ID
        }

        // คุณสามารถ Implement Method อื่นๆ ที่เกี่ยวข้องกับการจัดการผู้ใช้ได้ที่นี่
    }
}
