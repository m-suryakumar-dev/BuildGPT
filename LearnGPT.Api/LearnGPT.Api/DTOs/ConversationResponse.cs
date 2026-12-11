namespace LearnGPT.Api.DTOs
{
    public class ConversationResponse
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }
    }
}
