using LearnGPT.Api.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace LearnGPT.Api.Authorization
{
    public class ConversationOwnerAuthorizationHandler
        : AuthorizationHandler<ConversationOwnerRequirement, Conversation>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            ConversationOwnerRequirement requirement,
            Conversation resource)
        {
            var userIdClaim =
                context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? context.User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out var currentUserId))
            {
                return Task.CompletedTask;
            }

            if (resource.UserId == currentUserId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}