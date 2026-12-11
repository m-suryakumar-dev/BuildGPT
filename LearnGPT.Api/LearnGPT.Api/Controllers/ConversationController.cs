
using System.Security.Claims;
using LearnGPT.Api.DTOs;
using LearnGPT.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LearnGPT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConversationController : ControllerBase
    {
        private readonly ConversationService _conversationService;

        public ConversationController(
            ConversationService conversationService)
        {
            _conversationService = conversationService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateConversation(
            [FromBody] CreateConversationRequest request)
        {
            // 1. Extract authenticated user's ID from JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            // 2. Validate the user ID
            if (!int.TryParse(userIdClaim, out var currentUserId))
            {
                return Unauthorized("Invalid user identity.");
            }

            // 3. Call the service
            var response = await _conversationService
                .CreateConversationAsync(request, currentUserId);

            // 4. Return HTTP 201 Created
            return StatusCode(StatusCodes.Status201Created, response);
        }



        [HttpGet]
        public async Task<IActionResult> GetMyConversations()
        {
            // 1. Extract authenticated user's ID
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            // 2. Validate user ID
            if (!int.TryParse(userIdClaim, out var currentUserId))
            {
                return Unauthorized("Invalid user identity.");
            }

            // 3. Get only the authenticated user's conversations
            var conversations = await _conversationService
                .GetMyConversationsAsync(currentUserId);

            // 4. Return HTTP 200
            return Ok(conversations);
        }


        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteConversation(int id)
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userId, out var currentUserId))
            {
                return Unauthorized();
            }

            var result = await _conversationService
                .DeleteConversationAsync(id, currentUserId);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }


    }
}
