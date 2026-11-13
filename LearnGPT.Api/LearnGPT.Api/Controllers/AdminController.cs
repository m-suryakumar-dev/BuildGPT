using LearnGPT.Api.Models;
using LearnGPT.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LearnGPT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly UserService _userService;

        public AdminController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var totalUsers = await _userService.GetTotalUsers();
            var totalAdmins = await _userService.GetTotalAdmins();

            return Ok(new
            {
                message = "Welcome to the LearnGPT Admin Dashboard!",
                totalUsers,
                totalAdmins,
                isAuthenticated = User.Identity?.IsAuthenticated
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsers();

            return Ok(users);
        }

        [HttpGet("users/{id:int}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserResponseById(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            return Ok(user);
        }

        [HttpDelete("users/{id:int}")]
        public async Task<IActionResult> DeleteUserById(int id)
        {
            bool isDeleted = await _userService.DeleteUserProfile(id);
            if (!isDeleted)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }
            return Ok(new
            {
                message = "User account deactivated successfully."
            });
        }
    }
}