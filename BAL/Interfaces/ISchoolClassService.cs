using BAL.DTOs;

namespace BAL.Interfaces;

public interface ISchoolClassService
{
    Task<IReadOnlyList<SchoolClassDto>> GetForTeacherAsync(string teacherId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SchoolClassDto>> GetAllClassesAsync(CancellationToken cancellationToken = default);
    Task<SchoolClassDto?> GetAsync(int classId, string teacherId, CancellationToken cancellationToken = default);
    Task<SchoolClassDto> CreateAsync(SchoolClassDto schoolClass, string teacherId, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(SchoolClassDto schoolClass, string teacherId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int classId, string teacherId, CancellationToken cancellationToken = default);
}
