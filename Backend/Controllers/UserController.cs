using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="User")]
    public class UserController:ControllerBase
    {
        [HttpGet("data")]
        public IActionResult GetUserData()
        {
            return Ok("This is user data.");
        }
    }
}
