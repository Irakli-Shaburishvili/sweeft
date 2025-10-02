using SchoolApp.Models;

namespace SchoolApp.Repository
{
    public interface ITeacherRepository
    {
        List<Teacher> GetAllTeachersByStudent(string studentName);
    }
}
