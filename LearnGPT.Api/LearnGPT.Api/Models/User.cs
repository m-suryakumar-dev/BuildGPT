namespace LearnGPT.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User";

        public bool IsDeleted { get; set; } = false;

        public UserCredential? UserCredential { get; set; }

        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    }

}
