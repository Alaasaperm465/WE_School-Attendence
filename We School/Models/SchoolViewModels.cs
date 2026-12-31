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

// Admin Management ViewModels
public sealed class AdminUserFormViewModel
{
    public string? Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Full name")]
    public string DisplayName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string? Password { get; set; }

    [DataType(DataType.Password), Compare(nameof(Password))]
    [Display(Name = "Confirm password")]
    public string? ConfirmPassword { get; set; }

    [Display(Name = "Role")]
    public string? Role { get; set; }

    public IReadOnlyList<SelectListItem> AvailableRoles { get; set; } = [];
    public bool IsNewUser => string.IsNullOrEmpty(Id);
    public bool IsEdit => !IsNewUser;
}

public sealed class TeacherClassAssignmentViewModel
{
    public string TeacherId { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string TeacherEmail { get; set; } = string.Empty;
    public List<SchoolClassAssignmentViewModel> AssignedClasses { get; set; } = [];
    public List<SelectListItem> AvailableClasses { get; set; } = [];
}

public sealed class SchoolClassAssignmentViewModel
{
    public int Id { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public sealed class AdminUserListViewModel
{
    public IReadOnlyList<AdminUserItemViewModel> Users { get; set; } = [];
}

public sealed class AdminUserItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Role { get; set; }
}

public sealed class AdminTeacherListViewModel
{
    public IReadOnlyList<AdminTeacherItemViewModel> Teachers { get; set; } = [];
    public IReadOnlyList<AdminUserItemViewModel> Administrators { get; set; } = [];
}

public sealed class AdminTeacherItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int AssignedClassCount { get; set; }
}

// Role Authorization ViewModels
public sealed class RoleAuthorizationListViewModel
{
    public IReadOnlyList<UserAuthorizationItemViewModel> UserAuthorizations { get; set; } = [];
}

public sealed class UserAuthorizationItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
    public bool IsAdmin { get; set; }
    public bool IsTeacher { get; set; }
    public bool IsStudent { get; set; }
}

public sealed class RoleListViewModel
{
    public IReadOnlyList<RoleItemViewModel> Roles { get; set; } = [];
}

public sealed class RoleItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int UserCount { get; set; }
}

public sealed class RoleDetailViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<RoleUserItemViewModel> Users { get; set; } = [];
}

public sealed class RoleUserItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
