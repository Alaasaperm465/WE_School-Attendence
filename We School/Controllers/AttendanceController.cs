using System.Security.Claims;
using BAL.DTOs;
using BAL.Interfaces;
using DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using We_School.Models;

namespace We_School.Controllers;

[Authorize]
public sealed class AttendanceController(
    ISchoolClassService classes,
    IAttendanceService attendance,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Daily(int? classId, DateOnly? date, CancellationToken cancellationToken)
    {
        var model = new DailyAttendanceViewModel
        {
            ClassId = classId ?? 0,
            Date = date ?? DateOnly.FromDateTime(DateTime.Today)
        };
        await PopulateClassesAsync(model, cancellationToken);

        if (classId.HasValue)
        {
            var records = await attendance.GetDailyAsync(classId.Value, model.Date,
                User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
            if (records is null)
            {
                return NotFound();
            }

            model.Students = records.Select(record => new AttendanceItemViewModel
            {
                StudentId = record.StudentId,
                StudentName = record.StudentName,
                StudentCode = record.StudentCode,
                Status = record.Status ?? AttendanceStatus.Present,
                Note = record.Note
            }).ToList();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Daily(DailyAttendanceViewModel model, CancellationToken cancellationToken)
    {
        if (model.Students.Any(student => student.Status is null))
        {
            ModelState.AddModelError(nameof(model.Students), localizer["Choose an attendance status for every student."].Value);
        }

        if (!ModelState.IsValid)
        {
            await PopulateClassesAsync(model, cancellationToken);
            return View(model);
        }

        var entries = model.Students.Select(student => new AttendanceEntryDto(
            student.StudentId,
            student.Status!.Value,
            student.Note)).ToList();

        try
        {
            await attendance.SaveDailyAsync(model.ClassId, model.Date,
                User.FindFirstValue(ClaimTypes.NameIdentifier)!, entries, cancellationToken);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, localizer[exception.Message].Value);
            await PopulateClassesAsync(model, cancellationToken);
            return View(model);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        TempData["Success"] = localizer["Attendance saved."].Value;
        return RedirectToAction(nameof(Daily), new { classId = model.ClassId, date = model.Date });
    }

    private async Task PopulateClassesAsync(DailyAttendanceViewModel model, CancellationToken cancellationToken)
    {
        var teacherClasses = await classes.GetForTeacherAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
        model.Classes = teacherClasses.Select(schoolClass => new SelectListItem(
            schoolClass.ClassName,
            schoolClass.Id.ToString(),
            schoolClass.Id == model.ClassId)).ToList();
    }
}
