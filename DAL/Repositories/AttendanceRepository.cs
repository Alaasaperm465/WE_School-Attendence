using DAL.Context;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public sealed class AttendanceRepository(SchoolDbContext context) : IAttendanceRepository
{
    public async Task<IReadOnlyList<Attendance>> GetForClassAndDateAsync(int classId, DateOnly date, CancellationToken cancellationToken = default) =>
        await context.Attendances.AsNoTracking()
            .Include(attendance => attendance.Student)
            .Where(attendance => attendance.ClassId == classId && attendance.AttendanceDate == date)
            .OrderBy(attendance => attendance.Student.FullName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Attendance>> GetForClassAndRangeAsync(int classId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default) =>
        await context.Attendances.AsNoTracking()
            .Include(attendance => attendance.Student)
            .Where(attendance => attendance.ClassId == classId
                && attendance.AttendanceDate >= from && attendance.AttendanceDate <= to)
            .OrderBy(attendance => attendance.AttendanceDate)
            .ThenBy(attendance => attendance.Student.FullName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Attendance>> GetForStudentAsync(int studentId, string teacherId, CancellationToken cancellationToken = default) =>
        await context.Attendances.AsNoTracking()
            .Include(attendance => attendance.Student)
            .Where(attendance => attendance.StudentId == studentId && attendance.Class.TeacherId == teacherId)
            .OrderByDescending(attendance => attendance.AttendanceDate)
            .ToListAsync(cancellationToken);

    public Task<bool> HasAttendanceForStudentAsync(int studentId, CancellationToken cancellationToken = default) =>
        context.Attendances.AnyAsync(attendance => attendance.StudentId == studentId, cancellationToken);

    public Task AddAsync(Attendance attendance, CancellationToken cancellationToken = default) =>
        context.Attendances.AddAsync(attendance, cancellationToken).AsTask();

    public void Update(Attendance attendance) => context.Attendances.Update(attendance);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
