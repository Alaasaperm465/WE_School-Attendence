using System.Security.Claims;
using BAL.DTOs;
using BAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using We_School.Models;

namespace We_School.Controllers;

[Authorize]
public sealed class ClassesController(
    ISchoolClassService classes,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var teacherId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var model = new ClassListViewModel
        {
            Classes = await classes.GetForTeacherAsync(teacherId, cancellationToken)
        };
        return View(model);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new SchoolClassFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SchoolClassFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var dto = new SchoolClassDto(0, model.ClassName, model.GradeLevel, model.AcademicYear, model.Description);
        await classes.CreateAsync(dto, User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
        TempData["Success"] = localizer["Class created."].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var schoolClass = await classes.GetAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
        if (schoolClass is null)
        {
            return NotFound();
        }

        return View("Form", new SchoolClassFormViewModel
        {
            Id = schoolClass.Id,
            ClassName = schoolClass.ClassName,
            GradeLevel = schoolClass.GradeLevel,
            AcademicYear = schoolClass.AcademicYear,
            Description = schoolClass.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SchoolClassFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var dto = new SchoolClassDto(model.Id, model.ClassName, model.GradeLevel, model.AcademicYear, model.Description);
        if (!await classes.UpdateAsync(dto, User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken))
        {
            return NotFound();
        }

        TempData["Success"] = localizer["Class updated."].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await classes.DeleteAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
        TempData[deleted ? "Success" : "Error"] = deleted
            ? localizer["Class deleted."].Value
            : localizer["The class could not be deleted. Remove its students first."].Value;
        return RedirectToAction(nameof(Index));
    }
}
