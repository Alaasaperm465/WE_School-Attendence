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
public sealed class ExcelController(
    ISchoolClassService classes,
    IStudentSpreadsheetService spreadsheets,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    private const long MaximumUploadBytes = 10 * 1024 * 1024;

    [HttpGet]
    public async Task<IActionResult> Import(int? classId, CancellationToken cancellationToken)
    {
        var model = new StudentImportViewModel { ClassId = classId ?? 0 };
        await PopulateClassesAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaximumUploadBytes)]
    public async Task<IActionResult> Import(StudentImportViewModel model, CancellationToken cancellationToken)
    {
        if (model.File is null || model.File.Length == 0)
        {
            ModelState.AddModelError(nameof(model.File), localizer["Choose an Excel workbook to upload."].Value);
        }
        else if (!string.Equals(Path.GetExtension(model.File.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(model.File), localizer["Only .xlsx workbooks are supported."].Value);
        }
        else if (model.File.Length > MaximumUploadBytes)
        {
            ModelState.AddModelError(nameof(model.File), localizer["The workbook must be 10 MB or smaller."].Value);
        }

        if (!ModelState.IsValid)
        {
            await PopulateClassesAsync(model, cancellationToken);
            return View(model);
        }

        try
        {
            await using var stream = model.File!.OpenReadStream();
            var result = await spreadsheets.ImportStudentsAsync(
                stream,
                model.ClassId,
                User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                cancellationToken);
            model.ImportedCount = result.ImportedCount;
            model.Errors = result.Errors.Select(TranslateImportError).ToList();
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, localizer[exception.Message].Value);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        await PopulateClassesAsync(model, cancellationToken);
        return View(model);
    }

    [HttpGet]
    public IActionResult Template() => File(
        spreadsheets.CreateStudentTemplate(),
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "WeSchool-Student-Template.xlsx");

    [HttpGet]
    public async Task<IActionResult> ExportStudents(int classId, CancellationToken cancellationToken)
    {
        var workbook = await spreadsheets.ExportStudentsAsync(
            classId,
            User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            cancellationToken);
        return workbook is null
            ? NotFound()
            : File(workbook, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"students-class-{classId}.xlsx");
    }

    [HttpGet]
    public async Task<IActionResult> ExportAttendance(int classId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        if (from > to)
        {
            TempData["Error"] = localizer["The start date must be on or before the end date."].Value;
            return RedirectToAction("Index", "Reports", new { classId, from, to });
        }

        var workbook = await spreadsheets.ExportAttendanceAsync(
            classId,
            from,
            to,
            User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            cancellationToken);
        return workbook is null
            ? NotFound()
            : File(workbook, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"attendance-class-{classId}-{from:yyyyMMdd}-{to:yyyyMMdd}.xlsx");
    }

    private string TranslateImportError(string error)
    {
        var separator = error.IndexOf(": ", StringComparison.Ordinal);
        if (separator < 0 || !error.StartsWith("Row ", StringComparison.Ordinal))
        {
            return localizer[error].Value;
        }

        var rowNumber = error[4..separator];
        var detail = error[(separator + 2)..];
        const string codePrefix = "student code '";
        const string duplicateFileSuffix = "' is duplicated in this file.";
        const string duplicateClassSuffix = "' already exists in this class.";
        var localizedDetail = detail switch
        {
            "student code is required." => localizer["ImportStudentCodeRequired"].Value,
            _ when detail.StartsWith(codePrefix, StringComparison.Ordinal) && detail.EndsWith(duplicateFileSuffix, StringComparison.Ordinal)
                => localizer["ImportStudentCodeDuplicateFile", detail[codePrefix.Length..^duplicateFileSuffix.Length]].Value,
            _ when detail.StartsWith(codePrefix, StringComparison.Ordinal) && detail.EndsWith(duplicateClassSuffix, StringComparison.Ordinal)
                => localizer["ImportStudentCodeDuplicateClass", detail[codePrefix.Length..^duplicateClassSuffix.Length]].Value,
            _ => localizer[detail].Value
        };

        return localizer["Row {0}: {1}", rowNumber, localizedDetail].Value;
    }

    private async Task PopulateClassesAsync(StudentImportViewModel model, CancellationToken cancellationToken)
    {
        var teacherClasses = await classes.GetForTeacherAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, cancellationToken);
        model.Classes = teacherClasses.Select(schoolClass => new SelectListItem(
            schoolClass.ClassName,
            schoolClass.Id.ToString(),
            schoolClass.Id == model.ClassId)).ToList();
    }
}
