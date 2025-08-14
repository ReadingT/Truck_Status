using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Truck_Status_System.Models; // หากใช้ EF Core
using Truck_Status_System.ViewModel;
using Oracle.ManagedDataAccess.Client; // หากใช้ ADO.NET โดยตรง
using Microsoft.AspNetCore.Authentication;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Configuration; // สำหรับอ่าน Connection String
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace Truck_Status_System.Controllers
{
    public class AuthController : Controller
    {
        private readonly string _connectionString;

        public AuthController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("OracleConnection");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (OracleConnection connection = new OracleConnection(_connectionString))
                {
                    try
                    {
                        connection.Open();
                        string sql = "SELECT Seq_ID, Pass_Hash, Pass_Salt FROM t_Truck_Status_User_Log WHERE User_no = :Username";
                        using (OracleCommand command = new OracleCommand(sql, connection))
                        {
                            command.Parameters.Add(new OracleParameter(":Username", OracleDbType.Varchar2)).Value = model.Username;

                            using (OracleDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int userId = Convert.ToInt32(reader["Seq_ID"]);
                                    string storedHash = reader["Pass_Hash"].ToString();
                                    string storedSalt = reader["Pass_Salt"].ToString();

                                    // เปรียบเทียบรหัสผ่านที่ผู้ใช้ป้อนกับ Hash ที่เก็บไว้
                                    if (VerifyPassword(model.Password, storedHash, storedSalt))
                                    {
                                        // การ Login สำเร็จ สร้าง Claims และ Sign In ผู้ใช้
                                        var claims = new List<Claim>
                                        {
                                            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                                            new Claim(ClaimTypes.Name, model.Username),
                                            // คุณสามารถเพิ่ม Claims อื่นๆ ได้ เช่น Role
                                        };

                                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                                        var authProperties = new AuthenticationProperties
                                        {
                                            IsPersistent = model.RememberMe, // กำหนดว่า Cookie ควรอยู่ได้นานแค่ไหน
                                            ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : (DateTimeOffset?)null
                                        };

                                        await HttpContext.SignInAsync(
                                            CookieAuthenticationDefaults.AuthenticationScheme,
                                            new ClaimsPrincipal(claimsIdentity),
                                            authProperties);
                                        return Json(new { success = true }); // ส่ง success = true เมื่อ Login สำเร็จ
                                        //return RedirectToAction("Index", "Home"); // Redirect ไปยังหน้าหลัก
                                    }
                                    else
                                    {
                                        // รหัสผ่านไม่ถูกต้อง
                                        return Json(new { success = false, message = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง" });
                                        //ModelState.AddModelError(string.Empty, "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");
                                    }
                                }
                                else
                                {
                                    // ไม่พบผู้ใช้
                                    return Json(new { success = false, message = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง" });
                                    //ModelState.AddModelError(string.Empty, "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // ข้อผิดพลาดในการเชื่อมต่อหรืออื่น ๆ
                        return Json(new { success = false, message = "เกิดข้อผิดพลาดในการเชื่อมต่อหรือตรวจสอบข้อมูล: " + ex.Message });
                        // Log ข้อผิดพลาด
                        //ModelState.AddModelError(string.Empty, "เกิดข้อผิดพลาดในการเชื่อมต่อหรือตรวจสอบข้อมูล: " + ex.Message);
                    }
                }
            }

            // ModelState ไม่ถูกต้อง
            return Json(new { success = false, message = "กรุณากรอกชื่อผู้ใช้และรหัสผ่านให้ถูกต้อง" });
            // หาก ModelState ไม่ถูกต้อง จะกลับไปแสดง View พร้อมข้อผิดพลาด
            //return View(model);
        }

        private bool VerifyPassword(string enteredPassword, string storedHash, string storedSalt)
        {
            byte[] saltBytes = Convert.FromBase64String(storedSalt);
            using (var rfc2898DeriveBytes = new Rfc2898DeriveBytes(enteredPassword, saltBytes, 1000))
            {
                byte[] hashBytes = rfc2898DeriveBytes.GetBytes(20);
                return Convert.ToBase64String(hashBytes) == storedHash;
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // ตรวจสอบว่าชื่อผู้ใช้หรืออีเมลมีอยู่ในฐานข้อมูลแล้วหรือไม่
                if (await IsUsernameOrEmailExists(model.Username, model.Email))
                {
                    ModelState.AddModelError(string.Empty, "ชื่อผู้ใช้หรืออีเมลนี้ถูกใช้งานแล้ว");
                    return View(model);
                }

                // ดึง "run no" ล่าสุดจากฐานข้อมูล
                int latestRunNo = await GetLatestRunNo();
                int newRunNo = latestRunNo + 1;

                // เข้ารหัสรหัสผ่าน
                string salt = GenerateSalt();
                string hashedPassword = HashPassword(model.Password, salt);

                // บันทึกข้อมูลผู้ใช้ลงในฐานข้อมูล Oracle
                using (OracleConnection connection = new OracleConnection(_connectionString))
                {
                    try
                    {
                        connection.Open();
                        string sql = "INSERT INTO t_Truck_Status_User_Log (Seq_ID, User_no, Pass_Hash , Pass_Salt, EMAIL, RegistrationDate) " +
                                     "VALUES (:Seq, :Username, :PasswordHash, :PasswordSalt, :Email, SYSDATE)";
                        using (OracleCommand command = new OracleCommand(sql, connection))
                        {
                            command.Parameters.Add(new OracleParameter(":Seq", OracleDbType.Int32)).Value = newRunNo;
                            command.Parameters.Add(new OracleParameter(":Username", OracleDbType.Varchar2)).Value = model.Username;
                            command.Parameters.Add(new OracleParameter(":PasswordHash", OracleDbType.Varchar2)).Value = hashedPassword;
                            command.Parameters.Add(new OracleParameter(":PasswordSalt", OracleDbType.Varchar2)).Value = salt;
                            command.Parameters.Add(new OracleParameter(":Email", OracleDbType.Varchar2)).Value = model.Email;

                            int rowsAffected = await command.ExecuteNonQueryAsync(); // ใช้ Async
                            if (rowsAffected > 0)
                            {
                                // การลงทะเบียนสำเร็จ อาจจะ Redirect ไปยังหน้า Login
                                return RedirectToAction("Login", "Auth");
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, "เกิดข้อผิดพลาดในการบันทึกข้อมูล");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log ข้อผิดพลาด
                        ModelState.AddModelError(string.Empty, "เกิดข้อผิดพลาดในการเชื่อมต่อหรือบันทึกข้อมูล: " + ex.Message);
                    }
                }
            }

            // หาก ModelState ไม่ถูกต้อง จะกลับไปแสดง View พร้อมข้อผิดพลาด
            return View(model);
        }

        private async Task<int> GetLatestRunNo()
        {
            using (OracleConnection connection = new OracleConnection(_connectionString))
            {
                try
                {
                    await connection.OpenAsync();
                    string sql = "SELECT MAX(Seq_ID) FROM t_Truck_Status_User_Log";
                    using (OracleCommand command = new OracleCommand(sql, connection))
                    {
                        object result = await command.ExecuteScalarAsync();
                        if (result != DBNull.Value && result != null)
                        {
                            return Convert.ToInt32(result);
                        }
                        return 0; // ถ้ายังไม่มีผู้ใช้ จะเริ่มต้นที่ 1 ในการลงทะเบียนแรก
                    }
                }
                catch (Exception)
                {
                    // Log ข้อผิดพลาด
                    return 0; // ในกรณีเกิดข้อผิดพลาด ให้เริ่มต้นที่ 1 (หรือจัดการตามความเหมาะสม)
                }
            }
        }

        private async Task<bool>IsUsernameOrEmailExists(string username, string email)
        {
            using (OracleConnection connection = new OracleConnection(_connectionString))
            {
                try
                {
                    await connection.OpenAsync(); // ใช้ Async
                    string sql = "SELECT COUNT(*) FROM t_Truck_Status_User_Log WHERE User_no = :Username OR Email = :Email";
                    using (OracleCommand command = new OracleCommand(sql, connection))
                    {
                        command.Parameters.Add(new OracleParameter(":Username", OracleDbType.Varchar2)).Value = username;
                        command.Parameters.Add(new OracleParameter(":Email", OracleDbType.Varchar2)).Value = email;

                        int count = Convert.ToInt32(await command.ExecuteScalarAsync()); // ใช้ Async
                        return count > 0;
                    }
                }
                catch (Exception)
                {
                    // Log ข้อผิดพลาด
                    return true; // สมมติว่ามีอยู่เพื่อป้องกันการลงทะเบียนซ้ำในกรณีเกิดข้อผิดพลาด
                }
            }
        }

        private string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        private string HashPassword(string password, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            using (var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, saltBytes, 1000))
            {
                byte[] hashBytes = rfc2898DeriveBytes.GetBytes(20); // 20 ไบต์สำหรับ SHA-1
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
