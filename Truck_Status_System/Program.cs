using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System;
using Truck_Status_System.Data;
using Truck_Status_System.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient(); // เพิ่ม HttpClientFactory

// เพิ่ม Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login"; // เส้นทางไปยังหน้า Login
        options.LogoutPath = "/Auth/Logout"; // เส้นทางไปยังหน้า Logout
        options.AccessDeniedPath = "/Home/AccessDenied"; // เส้นทางเมื่อไม่มีสิทธิ์เข้าถึง
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20); // กำหนด Session หมดอายุ
        options.SlidingExpiration = true; // ต่ออายุ Cookie เมื่อมีการใช้งาน
    });

// Configure DbContext for Oracle
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleConnection")));

// Register UserService
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // เพิ่ม Middleware Authentication
app.UseAuthorization(); // เพิ่ม Middleware Authorization

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TruckStatusSummary}/{action=Progress}/{id?}");

app.Run();