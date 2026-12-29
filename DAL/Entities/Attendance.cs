using System.ComponentModel.DataAnnotations;

namespace DAL.Entities;

public sealed class Attendance
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int ClassId { get; set; }

    [DataType(DataType.Date)]
    public DateOnly AttendanceDate { get; set; }

    public AttendanceStatus Status { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }

    public Student Student { get; set; } = null!;
    public SchoolClass Class { get; set; } = null!;
}
