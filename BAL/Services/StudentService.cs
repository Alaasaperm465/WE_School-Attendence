using BAL.DTOs;
using BAL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BAL.Services;

public sealed class StudentService(
    ISchoolClassRepository classes,
    IStudentRepository students,
    IAttendanceRepository attendances) : IStudentService
{
    public async Task<IReadOnlyList<StudentDto>> GetForClassAsync(int classId, string teacherId, string? search = null, CancellationToken cancellationToken = default) =>
        (await students.GetForClassAsync(classId, teacherId, search, cancellationToken)).Select(Map).ToList();

    public async Task<StudentDto?> GetAsync(int studentId, string teacherId, CancellationToken cancellationToken = default)
    {
        var student = await students.GetForTeacherAsync(studentId, teacherId, cancellationToken);
        return student is null ? null : Map(student);
    }

    public async Task<StudentDto?> CreateAsync(StudentDto dto, string teacherId, CancellationToken cancellationToken = default)
    {
        if (await classes.GetForTeacherAsync(dto.ClassId, teacherId, cancellationToken) is null)
        {
            return null;
        }

        var code = dto.StudentCode.Trim();
        if (await students.StudentCodeExistsAsync(dto.ClassId, code, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException("A student with this code already exists in the selected class.");
        }

        var student = new Student
        {
            ClassId = dto.ClassId,
            FullName = dto.FullName.Trim(),
            StudentCode = code,
            PhoneNumber = Normalize(dto.PhoneNumber),
            ParentPhoneNumber = Normalize(dto.ParentPhoneNumber)
        };
        await students.AddAsync(student, cancellationToken);
        await students.SaveChangesAsync(cancellationToken);
        return Map(student);
    }

    public async Task<bool> UpdateAsync(StudentDto dto, string teacherId, CancellationToken cancellationToken = default)
    {
        var student = await students.GetForTeacherAsync(dto.Id, teacherId, cancellationToken);
        if (student is null)
        {
            return false;
        }

        if (await classes.GetForTeacherAsync(dto.ClassId, teacherId, cancellationToken) is null)
        {
            return false;
        }

        if (dto.ClassId != student.ClassId
            && await attendances.HasAttendanceForStudentAsync(dto.Id, cancellationToken))
        {
            throw new InvalidOperationException("A student with attendance history cannot be moved to another class.");
        }

        var code = dto.StudentCode.Trim();
        if (await students.StudentCodeExistsAsync(dto.ClassId, code, dto.Id, cancellationToken))
        {
            throw new InvalidOperationException("A student with this code already exists in the selected class.");
        }

        student.ClassId = dto.ClassId;
        student.FullName = dto.FullName.Trim();
        student.StudentCode = code;
        student.PhoneNumber = Normalize(dto.PhoneNumber);
        student.ParentPhoneNumber = Normalize(dto.ParentPhoneNumber);
        await students.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int studentId, string teacherId, CancellationToken cancellationToken = default)
    {
        var student = await students.GetForTeacherAsync(studentId, teacherId, cancellationToken);
        if (student is null || await attendances.HasAttendanceForStudentAsync(studentId, cancellationToken))
        {
            return false;
        }

        students.Remove(student);
        await students.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static StudentDto Map(Student student) => new(
        student.Id,
        student.ClassId,
        student.FullName,
        student.StudentCode,
        student.PhoneNumber,
        student.ParentPhoneNumber);
}
