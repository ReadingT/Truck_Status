// Controllers/UserController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Truck_Status_System.Data;
using Truck_Status_System.Models;

namespace Truck_Status_System.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // แสดงรายการผู้ใช้งาน
        public async Task<IActionResult> Index()
        {
            var users = await _context.TruckStatusUserLogs.ToListAsync();
            return View(users);
        }

        // แสดงฟอร์มแก้ไขผู้ใช้งาน
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.TruckStatusUserLogs.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LogId,UserId,Email,Timestamp")] TruckStatusUserLog user)
        {
            if (id != user.LogId) // ตรวจสอบความสอดคล้องของ ID
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // ดึงข้อมูล Record เดิมจากฐานข้อมูล
                    var existingUser = await _context.TruckStatusUserLogs.FindAsync(id);

                    if (existingUser == null)
                    {
                        return NotFound();
                    }

                    // อัปเดต Properties (ระวังเรื่อง Security และ Properties ที่ไม่ควรแก้ไข)
                    existingUser.UserId = user.UserId;
                    existingUser.Email = user.Email;
                    existingUser.Timestamp = user.Timestamp;

                    _context.Update(existingUser); // หรือ _context.Entry(existingUser).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index)); // Redirect ไปยังหน้า Index
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.LogId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // ถ้า ModelState ไม่ถูกต้อง หรือมีข้อผิดพลาด ให้กลับไปแสดง Form พร้อม Error
            return View(user);
        }

        // แสดงหน้ายืนยันการลบ
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.TruckStatusUserLogs.FirstOrDefaultAsync(m => m.LogId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: UserController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.TruckStatusUserLogs.FindAsync(id);
            _context.TruckStatusUserLogs.Remove(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.TruckStatusUserLogs.Any(e => e.LogId == id);
        }
    }
}