using BAL.DTOs;
using BAL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BAL.Services;

public sealed class SchoolClassService(
    ISchoolClassRepository classes,
    IStudentRepository students) : ISchoolClassService
{
    public async Task<IReadOnlyList<SchoolClassDto>> GetForTeacherAsync(string teacherId, CancellationToken cancellationToken = default) =>
        (await classes.GetForTeacherAsync(teacherId, cancellationToken)).Select(Map).ToList();

    public async Task<IReadOnlyList<SchoolClassDto>> GetAllClassesAsync(CancellationToken cancellationToken = default) =>
        (await classes.GetAllAsync(cancellationToken)).Select(Map).ToList();

    public async Task<SchoolClassDto?> GetAsync(int classId, string teacherId, CancellationToken cancellationToken = default)
    {
        var schoolClass = await classes.GetForTeacherAsync(classId, teacherId, cancellationToken);
        return schoolClass is null ? null : Map(schoolClass);
    }

    public async Task<SchoolClassDto> CreateAsync(SchoolClassDto dto, string teacherId, CancellationToken cancellationToken = default)
    {
        var schoolClass = new SchoolClass
        {
            ClassName = dto.ClassName.Trim(),
            GradeLevel = dto.GradeLevel.Trim(),
            AcademicYear = dto.AcademicYear.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            TeacherId = teacherId
        };
        await classes.AddAsync(schoolClass, cancellationToken);
        await classes.SaveChangesAsync(cancellationToken);
        return Map(schoolClass);
    }

    public async Task<bool> UpdateAsync(SchoolClassDto dto, string teacherId, CancellationToken cancellationToken = default)
    {
        var schoolClass = await classes.GetForTeacherAsync(dto.Id, teacherId, cancellationToken);
        if (schoolClass is null)
        {
            return false;
        }

        schoolClass.ClassName = dto.ClassName.Trim();
        schoolClass.GradeLevel = dto.GradeLevel.Trim();
        schoolClass.AcademicYear = dto.AcademicYear.Trim();
        schoolClass.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        await classes.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int classId, string teacherId, CancellationToken cancellationToken = default)
    {
        var schoolClass = await classes.GetForTeacherAsync(classId, teacherId, cancellationToken);
        if (schoolClass is null || (await students.GetForClassAsync(classId, teacherId, null, cancellationToken)).Count > 0)
        {
            return false;
        }

        classes.Remove(schoolClass);
        await classes.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static SchoolClassDto Map(SchoolClass schoolClass) => new(
        schoolClass.Id,
        schoolClass.ClassName,
        schoolClass.GradeLevel,
        schoolClass.AcademicYear,
        schoolClass.Description);
}
