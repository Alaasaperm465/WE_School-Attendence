using DAL.Entities;

namespace DAL.Interfaces;

public interface ISchoolClassRepository
{
    Task<IReadOnlyList<SchoolClass>> GetForTeacherAsync(string teacherId, CancellationToken cancellationToken = default);
    Task<SchoolClass?> GetForTeacherAsync(int classId, string teacherId, CancellationToken cancellationToken = default);
    Task<SchoolClass?> GetAsync(int classId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SchoolClass>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Student>> GetStudentsAsync(int classId, CancellationToken cancellationToken = default);
    Task AddAsync(SchoolClass schoolClass, CancellationToken cancellationToken = default);
    void Remove(SchoolClass schoolClass);
    void Update(SchoolClass schoolClass);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
