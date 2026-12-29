using System.ComponentModel.DataAnnotations;

namespace DAL.Entities;

public sealed class Student
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string StudentCode { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    public string? PhoneNumber { get; set; }

    [Phone, StringLength(30)]
    public string? ParentPhoneNumber { get; set; }

    public int ClassId { get; set; }
    public SchoolClass Class { get; set; } = null!;
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
