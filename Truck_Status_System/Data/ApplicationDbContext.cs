// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using Truck_Status_System.Models;

namespace Truck_Status_System.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TruckStatusUserLog> TruckStatusUserLogs { get; set; }
        public DbSet<DeliveryDelayInfo> DeliveryDelayInfo { get; set; }
        public DbSet<ShiftData> TruckStatusSummary { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Table ข้อมูลผู้ใช้งาน 
            modelBuilder.Entity<TruckStatusUserLog>().ToTable("T_TRUCK_STATUS_USER_LOG").HasKey(e => e.LogId);
            //View รอบรถ Delay แสดงใน Popup
            modelBuilder.Entity<DeliveryDelayInfo>().ToTable("V_ML_WARNING_DELAY").HasKey(e => e.ROW_NUM);
            //View Progressive Day,Night,All
            modelBuilder.Entity<ShiftData>().ToTable("V_ML_PROGRESS_SHIFT").HasKey(e => e.SHIFT);
            modelBuilder.Entity<ShiftData>().Property(e => e.SHIFT).HasColumnName("SHIFT");
            modelBuilder.Entity<ShiftData>().Property(e => e.ONPROCESS).HasColumnName("ONPROCESS");
            modelBuilder.Entity<ShiftData>().Property(e => e.FINISH).HasColumnName("FINISH");
            modelBuilder.Entity<ShiftData>().Property(e => e.DELAY).HasColumnName("DELAY");
            modelBuilder.Entity<ShiftData>().Property(e => e.TOTAL_TRUCK).HasColumnName("TOTAL_TRUCK");

            // คุณสามารถกำหนด configurations อื่นๆ ได้ที่นี่ เช่น mapping คอลัมน์
        }
    }
}