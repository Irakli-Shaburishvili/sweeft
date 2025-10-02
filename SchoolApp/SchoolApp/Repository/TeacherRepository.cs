using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Repository
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly SchoolContext _context;
        public TeacherRepository(SchoolContext context)
        {
            _context = context;
        }
        public List<Teacher> GetAllTeachersByStudent(string studentName)
        {
            return _context.Teachers
                .Include(t => t.TeacherPupils)
                .ThenInclude(tp => tp.Pupil)
                .Where(t => t.TeacherPupils.Any(tp => tp.Pupil.FirstName == studentName))
                .ToList();
        }
    }
}
