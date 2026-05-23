namespace SharedResources.Models
{
    public class TutorSubjectModel
    {
        public int UserId { get; set; }
        public UserModel User { get; set; } = new();
        public int SubjectId { get; set; }
        public SubjectModel Subject { get; set; } = new();
    }
}