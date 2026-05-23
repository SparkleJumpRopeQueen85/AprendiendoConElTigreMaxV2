namespace SharedResources.Models
{
    public class DepartmentModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<SubjectModel> Subjects { get; set; } = new List<SubjectModel>();
    }
}