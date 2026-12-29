using System.Security.Claims;
using BAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using We_School.Models;

namespace We_School.Controllers;

[Authorize]
public sealed class ReportsController(
    ISchoolClassService classes,
    IStudentService students,
    IAttendanceService attendance,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    public async Task<IActionResult> Index(int? classId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var model = new AttendanceReportViewModel
        {
            ClassId = classId,
            From = from ?? today.AddDays(-29),
            To = to ?? today
        };
        var teacherId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var teacherClasses = await classes.GetForTeacherAsync(teacherId, cancellationToken);
        model.Classes = teacherClasses.Select(schoolClass => new SelectListItem(
            schoolClass.ClassName,
            schoolClass.Id.ToString(),
            schoolClass.Id == classId)).ToList();

        if (model.From > model.To)
        {
            ModelState.AddModelError(string.Empty, localizer["The start date must be on or before the end date."].Value);
            return View(model);
        }

        if (classId.HasValue)
        {
            model.Report = await attendance.GetReportAsync(classId.Value, model.From, model.To, teacherId, cancellationToken);
            if (model.Report is null)
            {
                return NotFound();
            }
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> StudentHistory(int id, CancellationToken cancellationToken)
    {
        var teacherId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var student = await students.GetAsync(id, teacherId, cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        var records = await attendance.GetStudentHistoryAsync(id, teacherId, cancellationToken);
        return View(new StudentHistoryViewModel
        {
            Student = student,
            Records = records ?? []
        });
    }
}
