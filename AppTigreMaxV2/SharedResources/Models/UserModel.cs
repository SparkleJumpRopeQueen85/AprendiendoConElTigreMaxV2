namespace SharedResources.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string ProfilePhotoPath { get; set; } = string.Empty;
        public bool IsTutor { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<TutorSubjectModel> TutorSubjects { get; set; } = new List<TutorSubjectModel>();
        public ICollection<TutoringModel> TutoringSessions { get; set; } = new List<TutoringModel>();
        public ICollection<TutoringModel> TutoringAsStudent { get; set; } = new List<TutoringModel>();
    }
}