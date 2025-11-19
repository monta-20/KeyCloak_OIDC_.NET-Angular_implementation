using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController:ControllerBase
    {
        [HttpGet("user")]
        [Authorize(Roles = "User")]
        public IActionResult GetUserData()
        {
            return Ok("This is user data.");
        }
    }
}
