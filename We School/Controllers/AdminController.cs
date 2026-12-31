using System.Security.Claims;
using BAL.DTOs;
using BAL.Interfaces;
using DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using We_School.Models;

namespace We_School.Controllers;

//[Authorize(Roles = "Admin")]
public sealed class AdminController(
    IAdminService adminService,
    ISchoolClassService classService,
    IRoleAuthorizationService roleAuthorizationService,
    IStringLocalizer<SharedResource> localizer,
    UserManager<ApplicationUser> userManager) : Controller
{
    // Dashboard
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var teachers = await adminService.GetTeachersWithClassesAsync(cancellationToken);
        var administrators = await userManager.GetUsersInRoleAsync("Admin");
        var model = new AdminTeacherListViewModel
        {
            Teachers = teachers.Select(t => new AdminTeacherItemViewModel
            {
                Id = t.Id,
                DisplayName = t.DisplayName,
                Email = t.Email,
                AssignedClassCount = t.AssignedClasses.Count
            }).ToList(),
            Administrators = administrators.Select(admin => new AdminUserItemViewModel
            {
                Id = admin.Id,
                DisplayName = admin.DisplayName,
                Email = admin.Email ?? string.Empty,
                UserName = admin.UserName ?? string.Empty,
                Role = "Admin"
            }).ToList()
        };
        return View(model);
    }

    // User Management - List
    [HttpGet]
    public async Task<IActionResult> Users(CancellationToken cancellationToken)
    {
        var users = await adminService.GetAllUsersAsync(cancellationToken);
        var model = new AdminUserListViewModel
        {
            Users = users.Select(u => new AdminUserItemViewModel
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                DisplayName = u.DisplayName,
                Role = u.Role
            }).ToList()
        };
        return View(model);
    }

    // Add User
    [HttpGet]
    public async Task<IActionResult> AddUser(CancellationToken cancellationToken)
    {
        var roles = await adminService.GetAvailableRolesAsync(cancellationToken);
        var model = new AdminUserFormViewModel
        {
            AvailableRoles = roles.Select(r => new SelectListItem(r, r)).ToList()
        };
        return View("UserForm", model);
    }

    // Create User
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddUser(AdminUserFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var roles = await adminService.GetAvailableRolesAsync(cancellationToken);
            model.AvailableRoles = roles.Select(r => new SelectListItem(r, r)).ToList();
            return View("UserForm", model);
        }

        var userDto = new UserDto(string.Empty, model.Email, model.Email, model.DisplayName, model.Role);
        var password = model.Password ?? string.Empty;

        var result = await adminService.CreateUserAsync(userDto, password, model.Role, cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            var roles = await adminService.GetAvailableRolesAsync(cancellationToken);
            model.AvailableRoles = roles.Select(r => new SelectListItem(r, r)).ToList();
            return View("UserForm", model);
        }

        TempData["Success"] = localizer["User created successfully."].Value;
        return RedirectToAction(nameof(Users));
    }

    // Add Admin
    [HttpGet]
    public IActionResult AddAdmin()
    {
        return View("AdminForm", new AdminUserFormViewModel());
    }

    // Create Admin
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAdmin(AdminUserFormViewModel model, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), localizer["Password is required."].Value);
        }

        if (string.IsNullOrWhiteSpace(model.ConfirmPassword))
        {
            ModelState.AddModelError(nameof(model.ConfirmPassword), localizer["Password confirmation is required."].Value);
        }

        if (!ModelState.IsValid)
        {
            return View("AdminForm", model);
        }

        var adminDto = new UserDto(string.Empty, model.Email, model.Email, model.DisplayName, "Admin");
        var password = model.Password ?? string.Empty;

        var result = await adminService.CreateAdminAsync(adminDto, password, cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View("AdminForm", model);
        }

        TempData["Success"] = localizer["Admin account created successfully."].Value;
        return RedirectToAction(nameof(Users));
    }

    // Edit User
    [HttpGet]
    public async Task<IActionResult> EditUser(string id, CancellationToken cancellationToken)
    {
        var user = await adminService.GetUserAsync(id, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        var roles = await adminService.GetAvailableRolesAsync(cancellationToken);
        var model = new AdminUserFormViewModel
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
            Role = user.Role,
            AvailableRoles = roles.Select(r => new SelectListItem(r, r, r == user.Role)).ToList()
        };

        return View("UserForm", model);
    }

    // Update User
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditUser(AdminUserFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var roles = await adminService.GetAvailableRolesAsync(cancellationToken);
            model.AvailableRoles = roles.Select(r => new SelectListItem(r, r)).ToList();
            return View("UserForm", model);
        }

        var userDto = new UserDto(model.Id ?? string.Empty, model.Email, model.Email, model.DisplayName, model.Role);

        var result = await adminService.UpdateUserAsync(userDto, model.Password, cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            var roles = await adminService.GetAvailableRolesAsync(cancellationToken);
            model.AvailableRoles = roles.Select(r => new SelectListItem(r, r)).ToList();
            return View("UserForm", model);
        }

        TempData["Success"] = localizer["User updated successfully."].Value;
        return RedirectToAction(nameof(Users));
    }

    // Delete User
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id, CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (currentUserId == id)
        {
            TempData["Error"] = localizer["Cannot delete your own account."].Value;
            return RedirectToAction(nameof(Users));
        }

        var result = await adminService.DeleteUserAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                TempData["Error"] = error.Description;
            }

            return RedirectToAction(nameof(Users));
        }

        TempData["Success"] = localizer["User deleted successfully."].Value;
        return RedirectToAction(nameof(Users));
    }

    // Assign Classes to Teacher
    [HttpGet]
    public async Task<IActionResult> AssignClasses(string teacherId, CancellationToken cancellationToken)
    {
        var teacher = await adminService.GetTeachersWithClassesAsync(cancellationToken);
        var selectedTeacher = teacher.FirstOrDefault(t => t.Id == teacherId);

        if (selectedTeacher is null)
        {
            return NotFound();
        }

        var allClasses = await classService.GetAllClassesAsync(cancellationToken);
        var assignedClassIds = selectedTeacher.AssignedClasses.Select(c => c.Id).ToHashSet();
        var availableClasses = allClasses.Where(c => !assignedClassIds.Contains(c.Id)).ToList();

        var model = new TeacherClassAssignmentViewModel
        {
            TeacherId = selectedTeacher.Id,
            TeacherName = selectedTeacher.DisplayName,
            TeacherEmail = selectedTeacher.Email,
            AssignedClasses = selectedTeacher.AssignedClasses.Select(c => new SchoolClassAssignmentViewModel
            {
                Id = c.Id,
                ClassName = c.ClassName,
                GradeLevel = c.GradeLevel,
                AcademicYear = c.AcademicYear,
                Description = c.Description
            }).ToList(),
            AvailableClasses = availableClasses.Select(c => new SelectListItem(
                $"{c.ClassName} - {c.GradeLevel} ({c.AcademicYear})",
                c.Id.ToString()
            )).ToList()
        };

        return View(model);
    }

    // Assign Class
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignClass(string teacherId, int classId, CancellationToken cancellationToken)
    {
        var result = await adminService.AssignClassToTeacherAsync(teacherId, classId, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Errors.FirstOrDefault()?.Description ?? localizer["Failed to assign class."].Value;
            return RedirectToAction(nameof(AssignClasses), new { teacherId });
        }

        TempData["Success"] = localizer["Class assigned successfully."].Value;
        return RedirectToAction(nameof(AssignClasses), new { teacherId });
    }

    // Remove Class
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveClass(string teacherId, int classId, CancellationToken cancellationToken)
    {
        var result = await adminService.RemoveClassFromTeacherAsync(teacherId, classId, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Errors.FirstOrDefault()?.Description ?? localizer["Failed to remove class."].Value;
            return RedirectToAction(nameof(AssignClasses), new { teacherId });
        }

        TempData["Success"] = localizer["Class removed successfully."].Value;
        return RedirectToAction(nameof(AssignClasses), new { teacherId });
    }

    // Authorization & Roles Management
    [HttpGet]
    public async Task<IActionResult> Authorization(CancellationToken cancellationToken)
    {
        var userAuthorizations = await roleAuthorizationService.GetAllUsersAuthorizationAsync(cancellationToken);
        var model = new RoleAuthorizationListViewModel
        {
            UserAuthorizations = userAuthorizations.Select(u => new UserAuthorizationItemViewModel
            {
                Id = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                DisplayName = u.DisplayName,
                Roles = u.Roles.ToList(),
                IsAdmin = u.IsAdmin,
                IsTeacher = u.IsTeacher,
                IsStudent = u.IsStudent
            }).ToList()
        };
        return View(model);
    }

    // View All Roles
    [HttpGet]
    public async Task<IActionResult> Roles(CancellationToken cancellationToken)
    {
        var roles = await roleAuthorizationService.GetAllRolesWithUsersAsync(cancellationToken);
        var model = new RoleListViewModel
        {
            Roles = roles.Select(r => new RoleItemViewModel
            {
                Id = r.RoleId,
                Name = r.RoleName,
                UserCount = r.UserCount
            }).ToList()
        };
        return View(model);
    }

    // View Role Details
    [HttpGet]
    public async Task<IActionResult> RoleDetail(string roleId, CancellationToken cancellationToken)
    {
        var role = await roleAuthorizationService.GetRoleUsersAsync(roleId, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        var model = new RoleDetailViewModel
        {
            Id = role.RoleId,
            Name = role.RoleName,
            Users = role.Users.Select(u => new RoleUserItemViewModel
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                DisplayName = u.DisplayName
            }).ToList()
        };
        return View(model);
    }

    // Assign Role to User
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(string userId, string roleName, CancellationToken cancellationToken)
    {
        var result = await roleAuthorizationService.AssignRoleToUserAsync(userId, roleName, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Errors.FirstOrDefault()?.Description ?? localizer["Failed to assign role."].Value;
            return RedirectToAction(nameof(Users));
        }

        TempData["Success"] = localizer["Role assigned successfully."].Value;
        return RedirectToAction(nameof(Users));
    }

    // Remove Role from User
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveRole(string userId, string roleName, CancellationToken cancellationToken)
    {
        var result = await roleAuthorizationService.RemoveRoleFromUserAsync(userId, roleName, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Errors.FirstOrDefault()?.Description ?? localizer["Failed to remove role."].Value;
            return RedirectToAction(nameof(Users));
        }

        TempData["Success"] = localizer["Role removed successfully."].Value;
        return RedirectToAction(nameof(Users));
    }
}
