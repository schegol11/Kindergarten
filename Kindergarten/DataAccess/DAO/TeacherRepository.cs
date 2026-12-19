using Kindergarten.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace Kindergarten.DataAccess.DAO;

public class TeacherRepository
{
    private readonly AppDbContext _context;

    public TeacherRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Teacher> GetAllTeachers()
    {
        return _context.Teachers
            .Include(t => t.Services)
            .ToList();
    }

    public Teacher? GetTeacherCard(int teacherId)
    {
        return _context.Teachers
            .Include(t => t.Services)
                .ThenInclude(s => s.Enrollments)
                    .ThenInclude(e => e.Child)
            .FirstOrDefault(t => t.TeacherId == teacherId);
    }

    public async Task<Teacher> CreateTeacher(Teacher teacher)
    {
        await _context.Teachers.AddAsync(teacher);
        await _context.SaveChangesAsync();
        return teacher;
    }
}
