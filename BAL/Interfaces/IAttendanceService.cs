using BAL.DTOs;

namespace BAL.Interfaces;

public interface IAttendanceService
{
    Task<IReadOnlyList<AttendanceRowDto>?> GetDailyAsync(int classId, DateOnly date, string teacherId, CancellationToken cancellationToken = default);
    Task SaveDailyAsync(int classId, DateOnly date, string teacherId, IReadOnlyCollection<AttendanceEntryDto> entries, CancellationToken cancellationToken = default);
    Task<AttendanceReportDto?> GetReportAsync(int classId, DateOnly from, DateOnly to, string teacherId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AttendanceRowDto>?> GetStudentHistoryAsync(int studentId, string teacherId, CancellationToken cancellationToken = default);
}
