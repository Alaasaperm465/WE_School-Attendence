using System.ComponentModel.DataAnnotations;
using DAL.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace We_School.Models;

public sealed class SchoolClassFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Class name")]
    public string ClassName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Grade or level")]
    public string GradeLevel { get; set; } = string.Empty;

    [Required, StringLength(30)]
    [Display(Name = "Academic year")]
    public string AcademicYear { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public sealed class StudentFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int ClassId { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(40)]
    [Display(Name = "Student code")]
    public string StudentCode { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    [Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }

    [Phone, StringLength(30)]
    [Display(Name = "Parent phone number")]
    public string? ParentPhoneNumber { get; set; }

    public IReadOnlyList<SelectListItem> Classes { get; set; } = [];
}

public sealed class ClassListViewModel
{
    public IReadOnlyList<BAL.DTOs.SchoolClassDto> Classes { get; init; } = [];
}

public sealed class StudentListViewModel
{
    public int ClassId { get; init; }
    public string ClassName { get; init; } = string.Empty;
    public string? Search { get; init; }
    public IReadOnlyList<BAL.DTOs.StudentDto> Students { get; init; } = [];
}

public sealed class AttendanceItemViewModel
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentCode { get; set; } = string.Empty;
    public AttendanceStatus? Status { get; set; }
    public string? Note { get; set; }
}

public sealed class DailyAttendanceViewModel
{
    [Range(1, int.MaxValue)]
    public int ClassId { get; set; }

    [DataType(DataType.Date)]
    public DateOnly Date { get; set; }
    public IReadOnlyList<SelectListItem> Classes { get; set; } = [];
    public List<AttendanceItemViewModel> Students { get; set; } = [];
}

public sealed class AttendanceReportViewModel
{
    public int? ClassId { get; set; }
    [DataType(DataType.Date)]
    public DateOnly From { get; set; }
    [DataType(DataType.Date)]
    public DateOnly To { get; set; }
    public IReadOnlyList<SelectListItem> Classes { get; set; } = [];
    public BAL.DTOs.AttendanceReportDto? Report { get; set; }
}
