using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Truck_Status_System.Data;
using Truck_Status_System.Models;

public class TruckStatusSummary : Controller
{
    private readonly ApplicationDbContext _dbContext;

    public TruckStatusSummary(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IActionResult Progress()
    {
        ShiftStatusViewModel model = new ShiftStatusViewModel
        {
            DayShiftStatus = new Dictionary<string, int>()
            {
                {"ONPROCESS", 0},
                {"FINISH", 0},
                {"DELAY", 0},
                {"TOTAL_TRUCK", 0}
            },
            NightShiftStatus = new Dictionary<string, int>()
            {
                {"ONPROCESS", 0},
                {"FINISH", 0},
                {"DELAY", 0},
                {"TOTAL_TRUCK", 0}
            },
            AllShiftStatus = new Dictionary<string, int>()
            {
                {"ONPROCESS", 0},
                {"FINISH", 0},
                {"DELAY", 0},
                {"TOTAL_TRUCK", 0}
            }
        };

        try
        {
            var shiftDataList = _dbContext.TruckStatusSummary.ToList();

            foreach (var data in shiftDataList)
            {
                if (data.SHIFT?.ToLower() == "day")
                {
                    model.DayShiftStatus["TOTAL_TRUCK"] = data.TOTAL_TRUCK;
                    model.DayShiftStatus["ONPROCESS"] = data.ONPROCESS;
                    model.DayShiftStatus["FINISH"] = data.FINISH;
                    model.DayShiftStatus["DELAY"] = data.DELAY;
                }
                else if (data.SHIFT?.ToLower() == "night")
                {
                    model.NightShiftStatus["TOTAL_TRUCK"] = data.TOTAL_TRUCK;
                    model.NightShiftStatus["ONPROCESS"] = data.ONPROCESS;
                    model.NightShiftStatus["FINISH"] = data.FINISH;
                    model.NightShiftStatus["DELAY"] = data.DELAY;
                }
                else if (data.SHIFT?.ToLower() == "all")
                {
                    model.AllShiftStatus["TOTAL_TRUCK"] = data.TOTAL_TRUCK;
                    model.AllShiftStatus["ONPROCESS"] = data.ONPROCESS;
                    model.AllShiftStatus["FINISH"] = data.FINISH;
                    model.AllShiftStatus["DELAY"] = data.DELAY;
                }
                // ข้อมูล "total" อาจจะไม่ต้องประมวลผลที่นี่
            }
        }
        catch (Exception ex)
        {
            // Log ข้อผิดพลาด
            ModelState.AddModelError(string.Empty, "เกิดข้อผิดพลาดในการดึงข้อมูลจากฐานข้อมูล: " + ex.Message);
            return View(model);
        }

        return View(model);
    }
}