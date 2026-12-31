using BAL.DTOs;
using Microsoft.AspNetCore.Identity;

namespace BAL.Interfaces;

public interface IAdminService
{
    Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TeacherDto>> GetTeachersWithClassesAsync(CancellationToken cancellationToken = default);
    Task<UserDto?> GetUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<IdentityResult> CreateUserAsync(UserDto userDto, string password, string? roleName, CancellationToken cancellationToken = default);
    Task<IdentityResult> CreateAdminAsync(UserDto adminDto, string password, CancellationToken cancellationToken = default);
    Task<IdentityResult> UpdateUserAsync(UserDto userDto, string? newPassword, CancellationToken cancellationToken = default);
    Task<IdentityResult> DeleteUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetAvailableRolesAsync(CancellationToken cancellationToken = default);
    Task<IdentityResult> AssignClassToTeacherAsync(string teacherId, int classId, CancellationToken cancellationToken = default);
    Task<IdentityResult> RemoveClassFromTeacherAsync(string teacherId, int classId, CancellationToken cancellationToken = default);
}
