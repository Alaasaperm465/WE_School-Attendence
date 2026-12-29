using System.ComponentModel.DataAnnotations;
using BAL.DTOs;
using BAL.Interfaces;
using ClosedXML.Excel;
using DAL.Entities;
using DAL.Interfaces;

namespace BAL.Services;

public sealed class StudentSpreadsheetService(
    ISchoolClassRepository classes,
    IStudentRepository students,
    IAttendanceService attendance) : IStudentSpreadsheetService
{
    public byte[] CreateStudentTemplate()
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Students");
        worksheet.Cell(1, 1).Value = "Full Name";
        worksheet.Cell(1, 2).Value = "Student Code";
        worksheet.Cell(1, 3).Value = "Phone Number";
        worksheet.Cell(1, 4).Value = "Parent Phone Number";
        FormatWorksheet(worksheet, 4);
        worksheet.SheetView.FreezeRows(1);
        return ToBytes(workbook);
    }

    public async Task<StudentImportResultDto> ImportStudentsAsync(
        Stream workbookStream,
        int classId,
        string teacherId,
        CancellationToken cancellationToken = default)
    {
        if (await classes.GetForTeacherAsync(classId, teacherId, cancellationToken) is null)
        {
            throw new KeyNotFoundException("The selected class was not found.");
        }

        using var workbook = new XLWorkbook(workbookStream);
        var worksheet = workbook.Worksheets.FirstOrDefault()
            ?? throw new ArgumentException("The workbook does not contain a worksheet.", nameof(workbookStream));
        var expectedHeaders = new[] { "Full Name", "Student Code", "Phone Number", "Parent Phone Number" };
        for (var column = 1; column <= expectedHeaders.Length; column++)
        {
            if (!string.Equals(worksheet.Cell(1, column).GetString().Trim(), expectedHeaders[column - 1], StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("The worksheet headers do not match the student template. Download a fresh template and try again.", nameof(workbookStream));
            }
        }

        var errors = new List<string>();
        var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var validStudents = new List<Student>();
        var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;

        for (var rowNumber = 2; rowNumber <= lastRow; rowNumber++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var fullName = worksheet.Cell(rowNumber, 1).GetString().Trim();
            var code = worksheet.Cell(rowNumber, 2).GetString().Trim();
            var phone = Normalize(worksheet.Cell(rowNumber, 3).GetString());
            var parentPhone = Normalize(worksheet.Cell(rowNumber, 4).GetString());

            if (string.IsNullOrWhiteSpace(fullName) && string.IsNullOrWhiteSpace(code)
                && phone is null && parentPhone is null)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                errors.Add($"Row {rowNumber}: student code is required.");
                continue;
            }

            var student = new Student
            {
                ClassId = classId,
                FullName = fullName,
                StudentCode = code,
                PhoneNumber = phone,
                ParentPhoneNumber = parentPhone
            };
            var validationErrors = new List<ValidationResult>();
            if (!Validator.TryValidateObject(student, new ValidationContext(student), validationErrors, validateAllProperties: true))
            {
                errors.AddRange(validationErrors.Select(error => $"Row {rowNumber}: {error.ErrorMessage}"));
                continue;
            }

            if (!seenCodes.Add(code))
            {
                errors.Add($"Row {rowNumber}: student code '{code}' is duplicated in this file.");
                continue;
            }

            if (await students.StudentCodeExistsAsync(classId, code, cancellationToken: cancellationToken))
            {
                errors.Add($"Row {rowNumber}: student code '{code}' already exists in this class.");
                continue;
            }

            validStudents.Add(student);
        }

        foreach (var student in validStudents)
        {
            await students.AddAsync(student, cancellationToken);
        }

        if (validStudents.Count > 0)
        {
            await students.SaveChangesAsync(cancellationToken);
        }

        return new StudentImportResultDto(validStudents.Count, errors);
    }

    public async Task<byte[]?> ExportStudentsAsync(int classId, string teacherId, CancellationToken cancellationToken = default)
    {
        var schoolClass = await classes.GetForTeacherAsync(classId, teacherId, cancellationToken);
        if (schoolClass is null)
        {
            return null;
        }

        var classStudents = await students.GetForClassAsync(classId, teacherId, null, cancellationToken);
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Students");
        worksheet.Cell(1, 1).Value = "Full Name";
        worksheet.Cell(1, 2).Value = "Student Code";
        worksheet.Cell(1, 3).Value = "Phone Number";
        worksheet.Cell(1, 4).Value = "Parent Phone Number";
        for (var index = 0; index < classStudents.Count; index++)
        {
            var student = classStudents[index];
            var row = index + 2;
            worksheet.Cell(row, 1).Value = student.FullName;
            worksheet.Cell(row, 2).Value = student.StudentCode;
            worksheet.Cell(row, 3).Value = student.PhoneNumber;
            worksheet.Cell(row, 4).Value = student.ParentPhoneNumber;
        }

        worksheet.Cell(1, 6).Value = schoolClass.ClassName;
        FormatWorksheet(worksheet, 4);
        return ToBytes(workbook);
    }

    public async Task<byte[]?> ExportAttendanceAsync(
        int classId,
        DateOnly from,
        DateOnly to,
        string teacherId,
        CancellationToken cancellationToken = default)
    {
        var report = await attendance.GetReportAsync(classId, from, to, teacherId, cancellationToken);
        if (report is null)
        {
            return null;
        }

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Attendance");
        worksheet.Cell(1, 1).Value = "Student Name";
        worksheet.Cell(1, 2).Value = "Student Code";
        worksheet.Cell(1, 3).Value = "Attendance Date";
        worksheet.Cell(1, 4).Value = "Status";
        worksheet.Cell(1, 5).Value = "Note";
        for (var index = 0; index < report.Records.Count; index++)
        {
            var record = report.Records[index];
            var row = index + 2;
            worksheet.Cell(row, 1).Value = record.StudentName;
            worksheet.Cell(row, 2).Value = record.StudentCode;
            worksheet.Cell(row, 3).Value = record.Date.ToDateTime(TimeOnly.MinValue);
            worksheet.Cell(row, 3).Style.DateFormat.Format = "yyyy-mm-dd";
            worksheet.Cell(row, 4).Value = record.Status?.ToString() ?? string.Empty;
            worksheet.Cell(row, 5).Value = record.Note;
        }

        FormatWorksheet(worksheet, 5);
        return ToBytes(workbook);
    }

    private static string? Normalize(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void FormatWorksheet(IXLWorksheet worksheet, int columnCount)
    {
        var header = worksheet.Range(1, 1, 1, columnCount);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#3156A4");
        header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Row(1).Height = 24;
        if (worksheet.RangeUsed() is not null)
        {
            worksheet.RangeUsed()!.SetAutoFilter();
        }

        worksheet.Columns(1, columnCount).AdjustToContents();
        worksheet.SheetView.FreezeRows(1);
    }

    private static byte[] ToBytes(XLWorkbook workbook)
    {
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
