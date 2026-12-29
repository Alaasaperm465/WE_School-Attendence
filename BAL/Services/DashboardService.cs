using BAL.DTOs;
using BAL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BAL.Services;

public sealed class DashboardService(
    ISchoolClassRepository classes,
    IStudentRepository students,
    IAttendanceRepository attendances) : IDashboardService
{
    public async Task<DashboardSummaryDto> GetForTeacherAsync(string teacherId, DateOnly date, CancellationToken cancellationToken = default)
    {
        var teacherClasses = await classes.GetForTeacherAsync(teacherId, cancellationToken);
        var studentCount = 0;
        var present = 0;
        var absent = 0;
        var late = 0;
        var excused = 0;

        foreach (var schoolClass in teacherClasses)
        {
            studentCount += (await students.GetForClassAsync(schoolClass.Id, teacherId, null, cancellationToken)).Count;
            var records = await attendances.GetForClassAndDateAsync(schoolClass.Id, date, cancellationToken);
            present += records.Count(record => record.Status == AttendanceStatus.Present);
            absent += records.Count(record => record.Status == AttendanceStatus.Absent);
            late += records.Count(record => record.Status == AttendanceStatus.Late);
            excused += records.Count(record => record.Status == AttendanceStatus.Excused);
        }

        return new DashboardSummaryDto(teacherClasses.Count, studentCount, present, absent, late, excused);
    }
}
