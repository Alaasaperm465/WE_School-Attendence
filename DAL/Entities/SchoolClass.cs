using System.ComponentModel.DataAnnotations;

namespace DAL.Entities;

public sealed class SchoolClass
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string ClassName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string GradeLevel { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string AcademicYear { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    public string TeacherId { get; set; } = string.Empty;

    public ApplicationUser Teacher { get; set; } = null!;
    public ICollection<Student> Students { get; set; } = new List<Student>();
}
