using BAL.DTOs;
using BAL.Interfaces;
using DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BAL.Services;

public sealed class RoleAuthorizationService(
    RoleManager<Role> roleManager,
    UserManager<ApplicationUser> userManager) : IRoleAuthorizationService
{
    // Role Management
    public async Task<IReadOnlyList<RoleDto>> GetAllRolesAsync(CancellationToken cancellationToken = default)
    {
        var roles = await roleManager.Roles.ToListAsync(cancellationToken);
        return roles.Select(r => new RoleDto(r.Id, r.Name ?? string.Empty, r.Description)).ToList();
    }

    public async Task<RoleDto?> GetRoleAsync(string roleId, CancellationToken cancellationToken = default)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        return role is null ? null : new RoleDto(role.Id, role.Name ?? string.Empty, role.Description);
    }

    public async Task<IdentityResult> CreateRoleAsync(string roleName, string? description = null, CancellationToken cancellationToken = default)
    {
        if (await roleManager.RoleExistsAsync(roleName))
        {
            return IdentityResult.Failed(new IdentityError { Description = $"Role '{roleName}' already exists." });
        }

        return await roleManager.CreateAsync(new Role
        {
            Name = roleName,
            Description = description ?? string.Empty
        });
    }

    public async Task<IdentityResult> DeleteRoleAsync(string roleId, CancellationToken cancellationToken = default)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null)
        {
            return IdentityResult.Failed(new IdentityError { Description = "Role not found." });
        }

        // Check if role has users
        var usersInRole = await userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
        if (usersInRole.Count > 0)
        {
            return IdentityResult.Failed(new IdentityError { Description = $"Cannot delete role '{role.Name}'. It has {usersInRole.Count} user(s) assigned." });
        }

        return await roleManager.DeleteAsync(role);
    }

    // User-Role Assignment
    public async Task<IdentityResult> AssignRoleToUserAsync(string userId, string roleName, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return IdentityResult.Failed(new IdentityError { Description = "User not found." });
        }

        if (!await roleManager.RoleExistsAsync(roleName))
        {
            return IdentityResult.Failed(new IdentityError { Description = $"Role '{roleName}' does not exist." });
        }

        if (await userManager.IsInRoleAsync(user, roleName))
        {
            return IdentityResult.Failed(new IdentityError { Description = $"User is already in role '{roleName}'." });
        }

        return await userManager.AddToRoleAsync(user, roleName);
    }

    public async Task<IdentityResult> RemoveRoleFromUserAsync(string userId, string roleName, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return IdentityResult.Failed(new IdentityError { Description = "User not found." });
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            return IdentityResult.Failed(new IdentityError { Description = $"User is not in role '{roleName}'." });
        }

        return await userManager.RemoveFromRoleAsync(user, roleName);
    }

    public async Task<IdentityResult> RemoveAllRolesFromUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return IdentityResult.Failed(new IdentityError { Description = "User not found." });
        }

        var roles = await userManager.GetRolesAsync(user);
        if (roles.Count == 0)
        {
            return IdentityResult.Success;
        }

        return await userManager.RemoveFromRolesAsync(user, roles.ToList());
    }

    public async Task<IdentityResult> SetUserRolesAsync(string userId, IEnumerable<string> roleNames, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return IdentityResult.Failed(new IdentityError { Description = "User not found." });
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        var rolesToRemove = currentRoles.Except(roleNames).ToList();
        var rolesToAdd = roleNames.Except(currentRoles).ToList();

        // Remove roles
        if (rolesToRemove.Count > 0)
        {
            var removeResult = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
            {
                return removeResult;
            }
        }

        // Add roles
        if (rolesToAdd.Count > 0)
        {
            var addResult = await userManager.AddToRolesAsync(user, rolesToAdd);
            if (!addResult.Succeeded)
            {
                return addResult;
            }
        }

        return IdentityResult.Success;
    }

    // User Authorization Info
    public async Task<UserAuthorizationDto?> GetUserAuthorizationAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return null;
        }

        var roles = (await userManager.GetRolesAsync(user)).ToList();
        return new UserAuthorizationDto(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.DisplayName,
            roles,
            roles.Contains("Admin"),
            roles.Contains("Teacher"),
            roles.Contains("Student")
        );
    }

    public async Task<IReadOnlyList<UserAuthorizationDto>> GetAllUsersAuthorizationAsync(CancellationToken cancellationToken = default)
    {
        var users = await userManager.Users.ToListAsync(cancellationToken);
        var result = new List<UserAuthorizationDto>();

        foreach (var user in users)
        {
            var authorization = await GetUserAuthorizationAsync(user.Id, cancellationToken);
            if (authorization is not null)
            {
                result.Add(authorization);
            }
        }

        return result;
    }

    public async Task<IReadOnlyList<UserRoleAssignmentDto>> GetUserRoleAssignmentsAsync(CancellationToken cancellationToken = default)
    {
        var users = await userManager.Users.ToListAsync(cancellationToken);
        var assignments = new List<UserRoleAssignmentDto>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            foreach (var roleName in roles)
            {
                var role = await roleManager.FindByNameAsync(roleName);
                if (role is not null)
                {
                    assignments.Add(new UserRoleAssignmentDto(
                        user.Id,
                        user.UserName ?? string.Empty,
                        user.Email ?? string.Empty,
                        user.DisplayName,
                        role.Id,
                        role.Name ?? string.Empty
                    ));
                }
            }
        }

        return assignments;
    }

    // Role Info
    public async Task<RoleUserAssignmentDto?> GetRoleUsersAsync(string roleId, CancellationToken cancellationToken = default)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null)
        {
            return null;
        }

        var usersInRole = await userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
        var userDtos = usersInRole.Select(u => new UserDto(
            u.Id,
            u.UserName ?? string.Empty,
            u.Email ?? string.Empty,
            u.DisplayName,
            role.Name
        )).ToList();

        return new RoleUserAssignmentDto(
            role.Id,
            role.Name ?? string.Empty,
            usersInRole.Count,
            userDtos
        );
    }

    public async Task<IReadOnlyList<RoleUserAssignmentDto>> GetAllRolesWithUsersAsync(CancellationToken cancellationToken = default)
    {
        var roles = await roleManager.Roles.ToListAsync(cancellationToken);
        var result = new List<RoleUserAssignmentDto>();

        foreach (var role in roles)
        {
            var roleAssignment = await GetRoleUsersAsync(role.Id, cancellationToken);
            if (roleAssignment is not null)
            {
                result.Add(roleAssignment);
            }
        }

        return result;
    }

    // Authorization Checks
    public async Task<bool> IsUserInRoleAsync(string userId, string roleName, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user is not null && await userManager.IsInRoleAsync(user, roleName);
    }

    public async Task<bool> UserHasAnyRoleAsync(string userId, params string[] roleNames)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return false;

        foreach (var roleName in roleNames)
        {
            if (await userManager.IsInRoleAsync(user, roleName))
            {
                return true;
            }
        }

        return false;
    }

    public async Task<bool> UserHasAllRolesAsync(string userId, params string[] roleNames)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return false;

        foreach (var roleName in roleNames)
        {
            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                return false;
            }
        }

        return true;
    }
}
