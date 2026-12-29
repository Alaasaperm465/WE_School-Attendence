using BAL.DTOs;

namespace BAL.Interfaces;

public interface IStudentSpreadsheetService
{
    byte[] CreateStudentTemplate();
    Task<StudentImportResultDto> ImportStudentsAsync(Stream workbookStream, int classId, string teacherId, CancellationToken cancellationToken = default);
    Task<byte[]?> ExportStudentsAsync(int classId, string teacherId, CancellationToken cancellationToken = default);
    Task<byte[]?> ExportAttendanceAsync(int classId, DateOnly from, DateOnly to, string teacherId, CancellationToken cancellationToken = default);
}
