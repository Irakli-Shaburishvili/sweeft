namespace SchoolApp.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string Subject { get; set; } = null!;

        public ICollection<TeacherPupil> TeacherPupils { get; set; } = new List<TeacherPupil>();
    }
}
