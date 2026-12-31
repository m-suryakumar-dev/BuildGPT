using LearnGPT.Api.Data;
using LearnGPT.Api.DTOs;
using LearnGPT.Api.Models;
using Microsoft.EntityFrameworkCore;


namespace LearnGPT.Api.Services
{
    public class ConversationService
    {
        private readonly AppDbContext _context;

        public ConversationService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<ConversationResponse> CreateConversationAsync(
            CreateConversationRequest request,
            int currentUserId)
        {
            // 1. Validate the title
            var title = request.Title?.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Conversation title is required.");
            }

            // 2. Create a new Conversation entity
            var conversation = new Conversation
            {
                Title = title,
                UserId = currentUserId,
                CreatedAt = DateTime.UtcNow
            };

            // 3. Add the entity to EF Core's tracking
            _context.Conversations.Add(conversation);

            // 4. Save changes to the database
            await _context.SaveChangesAsync();

            // 5. Convert the entity into a response DTO
            return new ConversationResponse
            {
                Id = conversation.Id,
                Title = conversation.Title,
                CreatedAt = conversation.CreatedAt,
                UserId = conversation.UserId
            };
        }

        public async Task<List<ConversationResponse>> GetMyConversationsAsync(
            int currentUserId)
        {
            var conversations = await _context.Conversations
                .AsNoTracking()
                .Where(c => c.UserId == currentUserId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ConversationResponse
                {
                    Id = c.Id,
                    Title = c.Title,
                    CreatedAt = c.CreatedAt,
                    UserId = c.UserId
                })
                .ToListAsync();

            return conversations;
        }

        public async Task<bool> DeleteConversationAsync(
    int conversationId,
    int currentUserId)
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c =>
                    c.Id == conversationId &&
                    c.UserId == currentUserId);

            if (conversation == null)
            {
                return false;
            }

            _context.Conversations.Remove(conversation);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Conversation?> GetConversationByIdAsync(int id)
        {
            return await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}