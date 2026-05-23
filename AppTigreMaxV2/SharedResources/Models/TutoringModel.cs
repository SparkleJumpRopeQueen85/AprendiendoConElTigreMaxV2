namespace SharedResources.Models
{
    public class TutoringModel
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public UserModel Student { get; set; } = new();
        public int TutorId { get; set; }
        public UserModel Tutor { get; set; } = new();
        public int SubjectId { get; set; }
        public SubjectModel Subject { get; set; } = new();
        public int PlaceId { get; set; }
        public PlaceModel Place { get; set; } = new();
        public DateTime ScheduledDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public TutoringStatus Status { get; set; } = TutoringStatus.Pending;
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<MessageModel> Messages { get; set; } = new List<MessageModel>();
        public FeedbackModel? Feedback { get; set; }
    }
}