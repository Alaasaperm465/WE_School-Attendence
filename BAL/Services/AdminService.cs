using BAL.DTOs;
using BAL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BAL.Services;

public sealed class AdminService(
    UserManager<ApplicationUser> userManager,
    RoleManager<Role> roleManager,
    IUserRepository userRepository,
    ISchoolClassRepository classRepository) : IAdminService
{
    public async Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllUsersAsync(cancellationToken);
        var userDtos = new List<UserDto>(users.Count);

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            userDtos.Add(new UserDto(
                user.Id,
                user.UserName ?? string.Empty,
                user.Email ?? string.Empty,
                user.DisplayName,
                roles.FirstOrDefault()));
        }

        return userDtos;
    }

    public async Task<IReadOnlyList<TeacherDto>> GetTeachersWithClassesAsync(CancellationToken cancellationToken = default)
    {
        var allUsers = await userRepository.GetAllUsersAsync(cancellationToken);
        var teachers = new List<TeacherDto>();

        foreach (var user in allUsers)
        {
            var roles = await userManager.GetRolesAsync(user);
            if (roles.Contains("Teacher"))
            {
                var userWithClasses = await userRepository.GetByIdAsync(user.Id, cancellationToken);
                if (userWithClasses != null)
                {
                    teachers.Add(new TeacherDto(
                        userWithClasses.Id,
                        userWithClasses.DisplayName,
                        userWithClasses.Email ?? string.Empty,
                        userWithClasses.Classes.Select(c => new SchoolClassDto(c.Id, c.ClassName, c.GradeLevel, c.AcademicYear, c.Description)).ToList()
                    ));
                }
            }
        }

        return teachers;
    }

    public async Task<UserDto?> GetUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null) return null;

        var roles = await userManager.GetRolesAsync(user);
        return new UserDto(user.Id, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.DisplayName, roles.FirstOrDefault());
    }

    public async Task<IdentityResult> CreateUserAsync(UserDto userDto, string password, string? roleName, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(roleName) && !await roleManager.RoleExistsAsync(roleName))
        {
            return IdentityResult.Failed(new IdentityError { Description = $"Role '{roleName}' does not exist." });
        }

        var user = new ApplicationUser
        {
            UserName = userDto.Email,
            Email = userDto.Email,
            DisplayName = userDto.DisplayName.Trim()
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded) return result;

        if (!string.IsNullOrWhiteSpace(roleName))
        {
            result = await userManager.AddToRoleAsync(user, roleName);
            if (!result.Succeeded)
            {
                var deleteResult = await userManager.DeleteAsync(user);
                return deleteResult.Succeeded
                    ? result
                    : IdentityResult.Failed(result.Errors.Concat(deleteResult.Errors).ToArray());
            }
        }

        return IdentityResult.Success;
    }

    public async Task<IdentityResult> CreateAdminAsync(UserDto adminDto, string password, CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            UserName = adminDto.Email,
            Email = adminDto.Email,
            DisplayName = adminDto.DisplayName.Trim()
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded) return result;

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            result = await roleManager.CreateAsync(new Role { Name = "Admin" });
            if (!result.Succeeded)
            {
                var deleteResult = await userManager.DeleteAsync(user);
                return deleteResult.Succeeded
                    ? result
                    : IdentityResult.Failed(result.Errors.Concat(deleteResult.Errors).ToArray());
            }
        }

        result = await userManager.AddToRoleAsync(user, "Admin");
        if (!result.Succeeded)
        {
            var deleteResult = await userManager.DeleteAsync(user);
            return deleteResult.Succeeded
                ? result
                : IdentityResult.Failed(result.Errors.Concat(deleteResult.Errors).ToArray());
        }

        return IdentityResult.Success;
    }

    public async Task<IdentityResult> UpdateUserAsync(UserDto userDto, string? newPassword, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userDto.Id, cancellationToken);
        if (user is null) return IdentityResult.Failed(new IdentityError { Description = "User not found" });

        var requestedRole = string.IsNullOrWhiteSpace(userDto.Role) ? null : userDto.Role;
        if (requestedRole is not null && !await roleManager.RoleExistsAsync(requestedRole))
        {
            return IdentityResult.Failed(new IdentityError { Description = $"Role '{requestedRole}' does not exist." });
        }

        user.DisplayName = userDto.DisplayName.Trim();
        user.Email = userDto.Email;
        user.UserName = userDto.Email;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded) return result;

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            result = await userManager.ResetPasswordAsync(user, token, newPassword);
            if (!result.Succeeded) return result;
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        var rolesToAdd = requestedRole is not null && !currentRoles.Contains(requestedRole, StringComparer.OrdinalIgnoreCase)
            ? new[] { requestedRole }
            : Array.Empty<string>();
        if (rolesToAdd.Length > 0)
        {
            result = await userManager.AddToRolesAsync(user, rolesToAdd);
            if (!result.Succeeded) return result;
        }

        var rolesToRemove = currentRoles
            .Where(role => !string.Equals(role, requestedRole, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (rolesToRemove.Count > 0)
        {
            result = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!result.Succeeded) return result;
        }

        return IdentityResult.Success;
    }

    public async Task<IdentityResult> DeleteUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null) return IdentityResult.Failed(new IdentityError { Description = "User not found" });

        // Remove user from all roles
        var roles = await userManager.GetRolesAsync(user);
        if (roles.Count > 0)
        {
            await userManager.RemoveFromRolesAsync(user, roles.ToList());
        }

        return await userManager.DeleteAsync(user);
    }

    public async Task<IReadOnlyList<string>> GetAvailableRolesAsync(CancellationToken cancellationToken = default)
    {
        var roles = await roleManager.Roles.Select(r => r.Name ?? string.Empty).ToListAsync();
        return roles.Where(r => !string.IsNullOrEmpty(r)).ToList();
    }

    public async Task<IdentityResult> AssignClassToTeacherAsync(string teacherId, int classId, CancellationToken cancellationToken = default)
    {
        var teacher = await userRepository.GetByIdAsync(teacherId, cancellationToken);
        if (teacher is null) return IdentityResult.Failed(new IdentityError { Description = "Teacher not found" });

        var schoolClass = await classRepository.GetForTeacherAsync(classId, teacherId, cancellationToken);
        if (schoolClass is not null) return IdentityResult.Failed(new IdentityError { Description = "Class already assigned to this teacher" });

        var classToAssign = await classRepository.GetAsync(classId, cancellationToken);
        if (classToAssign is null) return IdentityResult.Failed(new IdentityError { Description = "Class not found" });

        // Update class with new teacher
        classToAssign.TeacherId = teacherId;
        classRepository.Update(classToAssign);
        await classRepository.SaveChangesAsync(cancellationToken);

        return IdentityResult.Success;
    }

    public async Task<IdentityResult> RemoveClassFromTeacherAsync(string teacherId, int classId, CancellationToken cancellationToken = default)
    {
        var teacher = await userRepository.GetByIdAsync(teacherId, cancellationToken);
        if (teacher is null) return IdentityResult.Failed(new IdentityError { Description = "Teacher not found" });

        var schoolClass = await classRepository.GetForTeacherAsync(classId, teacherId, cancellationToken);
        if (schoolClass is null) return IdentityResult.Failed(new IdentityError { Description = "Class not assigned to this teacher" });

        // Cannot remove a class if it has students
        var hasStudents = (await classRepository.GetStudentsAsync(classId, cancellationToken)).Count > 0;
        if (hasStudents)
        {
            return IdentityResult.Failed(new IdentityError { Description = "Cannot remove class with students assigned" });
        }

        classRepository.Remove(schoolClass);
        await classRepository.SaveChangesAsync(cancellationToken);

        return IdentityResult.Success;
    }
}
