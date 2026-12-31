using DAL.Entities;

namespace BAL.DTOs;

public sealed record SchoolClassDto(
    int Id,
    string ClassName,
    string GradeLevel,
    string AcademicYear,
    string? Description);

public sealed record StudentDto(
    int Id,
    int ClassId,
    string FullName,
    string StudentCode,
    string? PhoneNumber,
    string? ParentPhoneNumber);

public sealed record AttendanceEntryDto(int StudentId, AttendanceStatus Status, string? Note = null);

public sealed record AttendanceRowDto(
    int StudentId,
    string StudentName,
    string StudentCode,
    DateOnly Date,
    AttendanceStatus? Status,
    string? Note);

public sealed record AttendanceReportDayDto(AttendanceStatus? Status, string? Note);

public sealed record AttendanceReportStudentDto(
    int StudentId,
    string StudentName,
    string StudentCode,
    IReadOnlyList<AttendanceReportDayDto> Days);

public sealed record AttendanceReportDto(
    IReadOnlyList<AttendanceRowDto> Records,
    int PresentCount,
    int AbsentCount,
    int LateCount,
    int ExcusedCount,
    double AttendancePercentage,
    IReadOnlyList<DateOnly> Dates,
    IReadOnlyList<AttendanceReportStudentDto> Students);

public sealed record DashboardSummaryDto(
    int ClassCount,
    int StudentCount,
    int PresentToday,
    int AbsentToday,
    int LateToday,
    int ExcusedToday);

// Admin DTOs
public sealed record UserDto(
    string Id,
    string UserName,
    string Email,
    string DisplayName,
    string? Role);

public sealed record TeacherDto(
    string Id,
    string DisplayName,
    string Email,
    IReadOnlyList<SchoolClassDto> AssignedClasses);

// Role and Authorization DTOs
public sealed record RoleDto(
    string Id,
    string Name,
    string? Description);

public sealed record UserRoleAssignmentDto(
    string UserId,
    string UserName,
    string Email,
    string DisplayName,
    string RoleId,
    string RoleName);

public sealed record UserAuthorizationDto(
    string UserId,
    string UserName,
    string Email,
    string DisplayName,
    IReadOnlyList<string> Roles,
    bool IsAdmin,
    bool IsTeacher,
    bool IsStudent);

public sealed record RoleUserAssignmentDto(
    string RoleId,
    string RoleName,
    int UserCount,
    IReadOnlyList<UserDto> Users);

