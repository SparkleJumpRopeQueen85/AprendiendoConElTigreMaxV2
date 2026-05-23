namespace SharedResources.Models
{
    public class FeedbackModel
    {
        public int Id { get; set; }
        public int TutoringId { get; set; }
        public TutoringModel Tutoring { get; set; } = new();
        public int Rating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}