using System.ComponentModel.DataAnnotations;

namespace LearnGPT.Api.DTOs
{
    public class CreateConversationRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;
    }
}
