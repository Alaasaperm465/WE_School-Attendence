using DAL.Entities;

namespace DAL.Interfaces;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetForClassAsync(int classId, string teacherId, string? search, CancellationToken cancellationToken = default);
    Task<Student?> GetForTeacherAsync(int studentId, string teacherId, CancellationToken cancellationToken = default);
    Task<bool> StudentCodeExistsAsync(int classId, string studentCode, int? exceptStudentId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Student student, CancellationToken cancellationToken = default);
    void Remove(Student student);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
