using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Truck_Status_System.Models;
using Truck_Status_System.Services;

namespace Truck_Status_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Route จะเป็น /api/UsersApi
    public class UsersApiController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersApiController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TruckStatusUserLog>> GetAllUsers()
        {
            var users = _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpGet("{id}")] // Route จะเป็น /api/UsersApi/{id}
        public ActionResult<TruckStatusUserLog> GetUserById(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
    }
}