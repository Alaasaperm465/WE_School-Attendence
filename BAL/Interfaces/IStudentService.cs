using BAL.DTOs;

namespace BAL.Interfaces;

public interface IStudentService
{
    Task<IReadOnlyList<StudentDto>> GetForClassAsync(int classId, string teacherId, string? search = null, CancellationToken cancellationToken = default);
    Task<StudentDto?> GetAsync(int studentId, string teacherId, CancellationToken cancellationToken = default);
    Task<StudentDto?> CreateAsync(StudentDto student, string teacherId, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(StudentDto student, string teacherId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int studentId, string teacherId, CancellationToken cancellationToken = default);
}
