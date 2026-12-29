using BAL.DTOs;
using BAL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BAL.Services;

public sealed class AttendanceService(
    ISchoolClassRepository classes,
    IStudentRepository students,
    IAttendanceRepository attendances) : IAttendanceService
{
    public async Task<IReadOnlyList<AttendanceRowDto>?> GetDailyAsync(int classId, DateOnly date, string teacherId, CancellationToken cancellationToken = default)
    {
        if (await classes.GetForTeacherAsync(classId, teacherId, cancellationToken) is null)
        {
            return null;
        }

        var classStudents = await students.GetForClassAsync(classId, teacherId, null, cancellationToken);
        var saved = (await attendances.GetForClassAndDateAsync(classId, date, cancellationToken))
            .ToDictionary(record => record.StudentId);

        return classStudents.Select(student => saved.TryGetValue(student.Id, out var record)
            ? new AttendanceRowDto(student.Id, student.FullName, student.StudentCode, date, record.Status, record.Note)
            : new AttendanceRowDto(student.Id, student.FullName, student.StudentCode, date, null, null))
            .ToList();
    }

    public async Task SaveDailyAsync(int classId, DateOnly date, string teacherId, IReadOnlyCollection<AttendanceEntryDto> entries, CancellationToken cancellationToken = default)
    {
        if (await classes.GetForTeacherAsync(classId, teacherId, cancellationToken) is null)
        {
            throw new KeyNotFoundException("The selected class was not found.");
        }

        var classStudents = await students.GetForClassAsync(classId, teacherId, null, cancellationToken);
        if (entries.Select(entry => entry.StudentId).Distinct().Count() != entries.Count
            || entries.Count != classStudents.Count
            || entries.Any(entry => !Enum.IsDefined(entry.Status)))
        {
            throw new ArgumentException("Attendance must include one valid status for every student in the selected class.", nameof(entries));
        }

        var allowedIds = classStudents.Select(student => student.Id).ToHashSet();
        if (entries.Any(entry => !allowedIds.Contains(entry.StudentId)))
        {
            throw new ArgumentException("Attendance contains a student outside the selected class.", nameof(entries));
        }

        var existing = (await attendances.GetForClassAndDateAsync(classId, date, cancellationToken))
            .ToDictionary(record => record.StudentId);

        foreach (var entry in entries)
        {
            if (existing.TryGetValue(entry.StudentId, out var record))
            {
                record.Status = entry.Status;
                record.Note = Normalize(entry.Note);
                attendances.Update(record);
            }
            else
            {
                await attendances.AddAsync(new Attendance
                {
                    StudentId = entry.StudentId,
                    ClassId = classId,
                    AttendanceDate = date,
                    Status = entry.Status,
                    Note = Normalize(entry.Note)
                }, cancellationToken);
            }
        }

        await attendances.SaveChangesAsync(cancellationToken);
    }

    public async Task<AttendanceReportDto?> GetReportAsync(int classId, DateOnly from, DateOnly to, string teacherId, CancellationToken cancellationToken = default)
    {
        if (from > to)
        {
            throw new ArgumentException("The start date must be on or before the end date.", nameof(from));
        }

        if (await classes.GetForTeacherAsync(classId, teacherId, cancellationToken) is null)
        {
            return null;
        }

        var records = await attendances.GetForClassAndRangeAsync(classId, from, to, cancellationToken);
        var classStudents = await students.GetForClassAsync(classId, teacherId, null, cancellationToken);
        var recordsByStudentAndDate = records.ToDictionary(record => (record.StudentId, record.AttendanceDate));
        var dates = Enumerable.Range(0, to.DayNumber - from.DayNumber + 1)
            .Select(offset => from.AddDays(offset))
            .ToList();
        var reportStudents = classStudents.Select(student => new AttendanceReportStudentDto(
            student.Id,
            student.FullName,
            student.StudentCode,
            dates.Select(date =>
            {
                recordsByStudentAndDate.TryGetValue((student.Id, date), out var record);
                return new AttendanceReportDayDto(record?.Status, record?.Note);
            }).ToList()))
            .ToList();
        var rows = records.Select(Map).ToList();
        var present = records.Count(record => record.Status == AttendanceStatus.Present);
        var absent = records.Count(record => record.Status == AttendanceStatus.Absent);
        var late = records.Count(record => record.Status == AttendanceStatus.Late);
        var excused = records.Count(record => record.Status == AttendanceStatus.Excused);
        var percentage = records.Count == 0 ? 0 : (double)(present + late) / records.Count * 100;

        return new AttendanceReportDto(rows, present, absent, late, excused, percentage, dates, reportStudents);
    }

    public async Task<IReadOnlyList<AttendanceRowDto>?> GetStudentHistoryAsync(int studentId, string teacherId, CancellationToken cancellationToken = default)
    {
        if (await students.GetForTeacherAsync(studentId, teacherId, cancellationToken) is null)
        {
            return null;
        }

        return (await attendances.GetForStudentAsync(studentId, teacherId, cancellationToken)).Select(Map).ToList();
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static AttendanceRowDto Map(Attendance attendance) => new(
        attendance.StudentId,
        attendance.Student.FullName,
        attendance.Student.StudentCode,
        attendance.AttendanceDate,
        attendance.Status,
        attendance.Note);
}
