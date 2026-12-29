namespace We_School.Models;

public sealed class StudentHistoryViewModel
{
    public BAL.DTOs.StudentDto Student { get; init; } = null!;
    public IReadOnlyList<BAL.DTOs.AttendanceRowDto> Records { get; init; } = [];
}
