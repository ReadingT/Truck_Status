using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Truck_Status_System.Models;
using System.Net.Http;
using System.Threading.Tasks;

namespace Truck_Status_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        //Display Home/Index
        public IActionResult Index()
        {
            return View();
        }

        //Display Home/Privacy
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
