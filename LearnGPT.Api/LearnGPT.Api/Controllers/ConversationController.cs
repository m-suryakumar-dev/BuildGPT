
using LearnGPT.Api.Authorization;
using LearnGPT.Api.DTOs;
using LearnGPT.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LearnGPT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConversationController : ControllerBase
    {
        private readonly ConversationService _conversationService;
        private readonly IAuthorizationService _authorizationService;
        public ConversationController(
            ConversationService conversationService, IAuthorizationService authorizationService)
        {
            _conversationService = conversationService;
            _authorizationService = authorizationService;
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
        public async Task<IActionResult> DeleteConversation(int id)
        {
            // 1. Extract authenticated user's ID
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out var currentUserId))
            {
                return Unauthorized();
            }

            // 2. Retrieve the actual conversation resource
            var conversation =
                await _conversationService.GetConversationByIdAsync(id);

            if (conversation == null)
            {
                return NotFound();
            }

            // 3. Perform resource-based authorization
            var authorizationResult =
                await _authorizationService.AuthorizeAsync(
                    User,
                    conversation,
                    new ConversationOwnerRequirement());

            // 4. Reject unauthorized access
            if (!authorizationResult.Succeeded)
            {
                return NotFound();
            }

            // 5. Delete the authorized conversation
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
