namespace SharedResources.Models
{
    public class MessageModel
    {
        public int Id { get; set; }
        public int TutoringId { get; set; }
        public TutoringModel Tutoring { get; set; } = new();
        public int SenderId { get; set; }
        public UserModel Sender { get; set; } = new();
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}