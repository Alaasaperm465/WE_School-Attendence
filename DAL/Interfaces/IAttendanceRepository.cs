using DAL.Entities;

namespace DAL.Interfaces;

public interface IAttendanceRepository
{
    Task<IReadOnlyList<Attendance>> GetForClassAndDateAsync(int classId, DateOnly date, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Attendance>> GetForClassAndRangeAsync(int classId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Attendance>> GetForStudentAsync(int studentId, string teacherId, CancellationToken cancellationToken = default);
    Task<bool> HasAttendanceForStudentAsync(int studentId, CancellationToken cancellationToken = default);
    Task AddAsync(Attendance attendance, CancellationToken cancellationToken = default);
    void Update(Attendance attendance);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
