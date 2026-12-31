using BAL.DTOs;
using Microsoft.AspNetCore.Identity;

namespace BAL.Interfaces;

public interface IRoleAuthorizationService
{
    // Role Management
    Task<IReadOnlyList<RoleDto>> GetAllRolesAsync(CancellationToken cancellationToken = default);
    Task<RoleDto?> GetRoleAsync(string roleId, CancellationToken cancellationToken = default);
    Task<IdentityResult> CreateRoleAsync(string roleName, string? description = null, CancellationToken cancellationToken = default);
    Task<IdentityResult> DeleteRoleAsync(string roleId, CancellationToken cancellationToken = default);

    // User-Role Assignment
    Task<IdentityResult> AssignRoleToUserAsync(string userId, string roleName, CancellationToken cancellationToken = default);
    Task<IdentityResult> RemoveRoleFromUserAsync(string userId, string roleName, CancellationToken cancellationToken = default);
    Task<IdentityResult> RemoveAllRolesFromUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<IdentityResult> SetUserRolesAsync(string userId, IEnumerable<string> roleNames, CancellationToken cancellationToken = default);

    // User Authorization Info
    Task<UserAuthorizationDto?> GetUserAuthorizationAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserAuthorizationDto>> GetAllUsersAuthorizationAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserRoleAssignmentDto>> GetUserRoleAssignmentsAsync(CancellationToken cancellationToken = default);

    // Role Info
    Task<RoleUserAssignmentDto?> GetRoleUsersAsync(string roleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RoleUserAssignmentDto>> GetAllRolesWithUsersAsync(CancellationToken cancellationToken = default);

    // Authorization Checks
    Task<bool> IsUserInRoleAsync(string userId, string roleName, CancellationToken cancellationToken = default);
    Task<bool> UserHasAnyRoleAsync(string userId, params string[] roleNames);
    Task<bool> UserHasAllRolesAsync(string userId, params string[] roleNames);
}
