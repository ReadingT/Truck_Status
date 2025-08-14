using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Truck_Status_System.Data;
using Truck_Status_System.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("[controller]")] // Base route will be /DeliveryDelay
public class DeliveryDelayController : Controller
{
    
    private readonly ApplicationDbContext _dbContext;
    public DeliveryDelayController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    [HttpGet("GetOracleData")] // ตัวอย่าง Route ที่ Action Method
    public async Task<IActionResult> GetOracleData()
    {
        var delayInfoList = await _dbContext.DeliveryDelayInfo.ToListAsync();
        return PartialView("_DeliveryDelayInfoTable", delayInfoList);
    }
}