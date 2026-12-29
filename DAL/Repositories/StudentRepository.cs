using DAL.Context;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public sealed class StudentRepository(SchoolDbContext context) : IStudentRepository
{
    public async Task<IReadOnlyList<Student>> GetForClassAsync(int classId, string teacherId, string? search, CancellationToken cancellationToken = default)
    {
        var query = context.Students.AsNoTracking()
            .Where(student => student.ClassId == classId && student.Class.TeacherId == teacherId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(student => student.FullName.Contains(term) || student.StudentCode.Contains(term));
        }

        return await query.OrderBy(student => student.FullName).ToListAsync(cancellationToken);
    }

    public Task<Student?> GetForTeacherAsync(int studentId, string teacherId, CancellationToken cancellationToken = default) =>
        context.Students.SingleOrDefaultAsync(
            student => student.Id == studentId && student.Class.TeacherId == teacherId,
            cancellationToken);

    public Task<bool> StudentCodeExistsAsync(int classId, string studentCode, int? exceptStudentId = null, CancellationToken cancellationToken = default) =>
        context.Students.AnyAsync(student => student.ClassId == classId
            && student.StudentCode == studentCode
            && (!exceptStudentId.HasValue || student.Id != exceptStudentId.Value), cancellationToken);

    public Task AddAsync(Student student, CancellationToken cancellationToken = default) =>
        context.Students.AddAsync(student, cancellationToken).AsTask();

    public void Remove(Student student) => context.Students.Remove(student);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
