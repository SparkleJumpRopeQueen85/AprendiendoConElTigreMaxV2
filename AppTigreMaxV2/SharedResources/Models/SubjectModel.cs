using SharedResources.Models;

namespace SharedResources.Models
{
    public class SubjectModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public DepartmentModel? Department { get; set; }

        public ICollection<TutorSubjectModel> TutorSubjects { get; set; }
            = new List<TutorSubjectModel>();
    }
}