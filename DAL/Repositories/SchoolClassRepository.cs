using DAL.Context;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public sealed class SchoolClassRepository(SchoolDbContext context) : ISchoolClassRepository
{
    public async Task<IReadOnlyList<SchoolClass>> GetForTeacherAsync(string teacherId, CancellationToken cancellationToken = default) =>
        await context.Classes.AsNoTracking()
            .Where(schoolClass => schoolClass.TeacherId == teacherId)
            .OrderBy(schoolClass => schoolClass.ClassName)
            .ToListAsync(cancellationToken);

    public Task<SchoolClass?> GetForTeacherAsync(int classId, string teacherId, CancellationToken cancellationToken = default) =>
        context.Classes.SingleOrDefaultAsync(
            schoolClass => schoolClass.Id == classId && schoolClass.TeacherId == teacherId,
            cancellationToken);

    public async Task<SchoolClass?> GetAsync(int classId, CancellationToken cancellationToken = default) =>
        await context.Classes.FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);

    public async Task<IReadOnlyList<SchoolClass>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Classes.AsNoTracking()
            .OrderBy(schoolClass => schoolClass.ClassName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Student>> GetStudentsAsync(int classId, CancellationToken cancellationToken = default) =>
        await context.Students.AsNoTracking()
            .Where(s => s.ClassId == classId)
            .ToListAsync(cancellationToken);

    public Task AddAsync(SchoolClass schoolClass, CancellationToken cancellationToken = default) =>
        context.Classes.AddAsync(schoolClass, cancellationToken).AsTask();

    public void Remove(SchoolClass schoolClass) => context.Classes.Remove(schoolClass);

    public void Update(SchoolClass schoolClass) => context.Classes.Update(schoolClass);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
