using LearnGPT.Api.DTOs;
using LearnGPT.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LearnGPT.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
namespace LearnGPT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }


        [Authorize]
        [HttpGet("my-profile")]
        public IActionResult GetMyProfile()
        {
            var userId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            var email =
                User.FindFirst(ClaimTypes.Email)?.Value
                ?? User.FindFirst("email")?.Value;

            return Ok(new
            {
                message = "User identified successfully!",
                userId = userId,
                email = email,
                isAuthenticated = User.Identity?.IsAuthenticated
            });
        }


        [HttpGet("dashboard")]
        public async Task<IActionResult> GetUserDashboard()
        {
            // Get logged-in user's ID from JWT
            var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            // Retrieve user from database
            var user = await _userService.GetUserById(userId);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            // Prepare dashboard response
            var response = new UserDashboardResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false
            };

            return Ok(new
            {
                message = "Welcome to your LearnGPT dashboard!",
                user = response
            });
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateUserDetails(
                        UpdateUserRequest updateUserRequest)
        {
            // Get the logged-in user's ID from JWT claims.
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            try
            {
                bool isUpdated = await _userService.UpdateUserProfile(
                    userId,
                    updateUserRequest
                );

                if (!isUpdated)
                {
                    return NotFound(new
                    {
                        message = "User not found."
                    });
                }

                return Ok(new
                {
                    message = "User updated successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpDelete("profile")]
        public async Task<IActionResult> DeleteUserProfile()
        {
            // Get the logged-in user's ID from JWT claims.
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();
            bool isDeleted = await _userService.DeleteUserProfile(userId);
            if (!isDeleted)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }
            return Ok(new
            {
                message = "User deleted successfully."
            });
        }

    }

}