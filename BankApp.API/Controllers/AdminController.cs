using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]  // ← Только для Admin!
    public class AdminController : ControllerBase
    {
        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            return Ok(new
            {
                message = "Это админский endpoint! Только для Admin.",
                users = new[] { "user1", "user2", "admin" }
            });
        }

        [HttpGet("stats")]
        public IActionResult GetStatistics()
        {
            return Ok(new
            {
                message = "Статистика для админа",
                totalUsers = 10,
                totalAccounts = 25,
                totalBalance = 1000000
            });
        }
    }
}