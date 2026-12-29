using System.Security.Claims;
using BAL.DTOs;
using BAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using We_School.Models;

namespace We_School.Controllers;

[Authorize]
public sealed class StudentsController(
    ISchoolClassService classes,
    IStudentService students,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    public async Task<IActionResult> Index(int classId, string? search, CancellationToken cancellationToken)
    {
        var teacherId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var schoolClass = await classes.GetAsync(classId, teacherId, cancellationToken);
        if (schoolClass is null)
        {
            return NotFound();
        }

        return View(new StudentListViewModel
        {
            ClassId = classId,
            ClassName = schoolClass.ClassName,
            Search = search,
            Students = await students.GetForClassAsync(classId, teacherId, search, cancellationToken)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(int classId, CancellationToken cancellationToken)
    {
        var model = new StudentFormViewModel { ClassId = classId };
        if (!await PopulateClassesAsync(model, cancellationToken))
        {
            return NotFound();
        }

        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateClassesAsync(model, cancellationToken);
            return View("Form", model);
        }

        try
        {
            var created = await students.CreateAsync(ToDto(model), User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
            if (created is null)
            {
                return NotFound();
            }
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(nameof(model.StudentCode), localizer[exception.Message].Value);
            await PopulateClassesAsync(model, cancellationToken);
            return View("Form", model);
        }

        TempData["Success"] = localizer["Student added."].Value;
        return RedirectToAction(nameof(Index), new { classId = model.ClassId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var student = await students.GetAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        var model = new StudentFormViewModel
        {
            Id = student.Id,
            ClassId = student.ClassId,
            FullName = student.FullName,
            StudentCode = student.StudentCode,
            PhoneNumber = student.PhoneNumber,
            ParentPhoneNumber = student.ParentPhoneNumber
        };
        await PopulateClassesAsync(model, cancellationToken);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(StudentFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateClassesAsync(model, cancellationToken);
            return View("Form", model);
        }

        try
        {
            if (!await students.UpdateAsync(ToDto(model), User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, localizer[exception.Message].Value);
            await PopulateClassesAsync(model, cancellationToken);
            return View("Form", model);
        }

        TempData["Success"] = localizer["Student updated."].Value;
        return RedirectToAction(nameof(Index), new { classId = model.ClassId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int classId, CancellationToken cancellationToken)
    {
        var deleted = await students.DeleteAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
        TempData[deleted ? "Success" : "Error"] = deleted
            ? localizer["Student deleted."].Value
            : localizer["The student could not be deleted because attendance history exists or the student was not found."].Value;
        return RedirectToAction(nameof(Index), new { classId });
    }

    private async Task<bool> PopulateClassesAsync(StudentFormViewModel model, CancellationToken cancellationToken)
    {
        var teacherClasses = await classes.GetForTeacherAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
        model.Classes = teacherClasses.Select(schoolClass => new SelectListItem(
            $"{schoolClass.ClassName} - {schoolClass.AcademicYear}",
            schoolClass.Id.ToString(),
            schoolClass.Id == model.ClassId)).ToList();
        return teacherClasses.Any(schoolClass => schoolClass.Id == model.ClassId);
    }

    private static StudentDto ToDto(StudentFormViewModel model) => new(
        model.Id,
        model.ClassId,
        model.FullName,
        model.StudentCode,
        model.PhoneNumber,
        model.ParentPhoneNumber);
}
