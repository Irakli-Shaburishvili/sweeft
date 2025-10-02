using SchoolApp.Models;
using SchoolApp.Repository;

public class AppService
{
    private readonly ITeacherRepository _teacherRepository;

    public AppService(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public List<Teacher> GetAllTeachersByStudent(string studentName)
    {
        return _teacherRepository.GetAllTeachersByStudent(studentName);
    }
}
