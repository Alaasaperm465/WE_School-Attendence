# User-Role Authorization Structure

## Overview
This document describes the user-role relationship and authorization system implemented in the We School application. The system uses ASP.NET Identity with a role-based access control (RBAC) model.

## Database Schema

### Core Tables (ASP.NET Identity)

#### AspNetUsers
Stores user accounts and authentication information.

```
AspNetUsers
├── Id (PK) - string
├── UserName - string
├── Email - string
├── EmailConfirmed - bool
├── PasswordHash - string
├── DisplayName - string (custom)
├── Classes (FK) - relationship to SchoolClass
└── [Other identity fields]
```

#### AspNetRoles
Stores available roles in the system.

```
AspNetRoles
├── Id (PK) - string
├── Name - string (unique)
├── NormalizedName - string
└── ConcurrencyStamp - string
```

#### AspNetUserRoles (Junction Table)
Junction table that maps users to roles, establishing the many-to-many relationship.

```
AspNetUserRoles
├── UserId (FK) → AspNetUsers.Id
├── RoleId (FK) → AspNetRoles.Id
└── Primary Key: (UserId, RoleId)
```

This table ensures:
- One user can have multiple roles
- One role can be assigned to multiple users
- Prevents duplicate user-role assignments

### Relationship Diagram

```
AspNetUsers (1) ——— (Many) AspNetUserRoles (Many) ———— (1) AspNetRoles
   ↓
  Classes (via TeacherId FK)
```

## Default Roles

The application initializes three default roles on startup:

1. **Admin** - Full system access, can manage users, roles, classes, and teachers
2. **Teacher** - Can manage their assigned classes and record attendance
3. **Student** - Can view their own information

Additional roles can be created programmatically via the `IRoleAuthorizationService`.

## Authorization Implementation

### Services

#### IRoleAuthorizationService
Comprehensive service for managing user-role relationships:

**Role Management:**
- `CreateRoleAsync()` - Create new roles
- `DeleteRoleAsync()` - Delete roles (with validation)
- `GetAllRolesAsync()` - Retrieve all system roles
- `GetRoleAsync()` - Get specific role details

**User-Role Assignment:**
- `AssignRoleToUserAsync()` - Assign a role to a user
- `RemoveRoleFromUserAsync()` - Remove a role from a user
- `RemoveAllRolesFromUserAsync()` - Remove all roles from a user
- `SetUserRolesAsync()` - Set complete role set for a user

**Authorization Queries:**
- `GetUserAuthorizationAsync()` - Get user's authorization information
- `GetAllUsersAuthorizationAsync()` - Get all users' authorization info
- `IsUserInRoleAsync()` - Check if user has a specific role
- `UserHasAnyRoleAsync()` - Check if user has any of given roles
- `UserHasAllRolesAsync()` - Check if user has all given roles

**Role Reporting:**
- `GetUserRoleAssignmentsAsync()` - Get all user-role mappings
- `GetRoleUsersAsync()` - Get all users in a specific role
- `GetAllRolesWithUsersAsync()` - Get all roles with their users

### DTOs (Data Transfer Objects)

```csharp
// Role information
public record RoleDto(
	string Id,
	string Name,
	string? Description);

// User-role mapping
public record UserRoleAssignmentDto(
	string UserId,
	string UserName,
	string Email,
	string DisplayName,
	string RoleId,
	string RoleName);

// User authorization status
public record UserAuthorizationDto(
	string UserId,
	string UserName,
	string Email,
	string DisplayName,
	IReadOnlyList<string> Roles,
	bool IsAdmin,
	bool IsTeacher,
	bool IsStudent);

// Role with assigned users
public record RoleUserAssignmentDto(
	string RoleId,
	string RoleName,
	int UserCount,
	IReadOnlyList<UserDto> Users);
```

## Admin Controller Authorization Features

### New Actions

1. **Authorization** - Lists all users with their roles and authorization levels
   - View: Authorization.cshtml
   - Shows user details and role assignments
   - Quick links to edit user roles

2. **Roles** - Displays all roles and user counts
   - View: Roles.cshtml
   - Shows role overview with user assignment counts
   - Links to detailed role information

3. **RoleDetail** - Shows all users assigned to a specific role
   - View: RoleDetail.cshtml
   - Lists users with complete details

4. **AssignRole** - Assigns a role to a user
   - POST action
   - Validates role and user existence
   - Prevents duplicate assignments

5. **RemoveRole** - Removes a role from a user
   - POST action
   - Validates user-role relationship

## Access Control

### Authorize Attributes

All admin features require the `[Authorize(Roles = "Admin")]` attribute:

```csharp
[Authorize(Roles = "Admin")]
public sealed class AdminController : Controller
{
	// All actions restricted to Admin role
}
```

### Role-Based Navigation

The layout shows admin menu only to Admin users:

```html
@if (User.IsInRole("Admin"))
{
	<span class="sidebar-label mt-3">@L["ADMINISTRATION"]</span>
	<a asp-controller="Admin" asp-action="Index">@L["Admin Management"]</a>
}
```

## Usage Examples

### Assigning a Role to a User

```csharp
var result = await roleAuthorizationService.AssignRoleToUserAsync(
	userId: "user-id",
	roleName: "Teacher",
	cancellationToken: cancellationToken);

if (result.Succeeded)
{
	// Role assigned successfully
}
```

### Checking User Authorization

```csharp
// Check if user is admin
bool isAdmin = await roleAuthorizationService.IsUserInRoleAsync(
	userId: "user-id",
	roleName: "Admin");

// Check if user has any of given roles
bool hasTeachingRole = await roleAuthorizationService.UserHasAnyRoleAsync(
	userId: "user-id",
	"Teacher", "Admin");
```

### Getting User Authorization Info

```csharp
var userAuth = await roleAuthorizationService.GetUserAuthorizationAsync(
	userId: "user-id");

if (userAuth?.IsAdmin == true)
{
	// User is admin
}

foreach (var role in userAuth?.Roles ?? [])
{
	Console.WriteLine($"User has role: {role}");
}
```

### Retrieving All Users in a Role

```csharp
var roleUsers = await roleAuthorizationService.GetRoleUsersAsync(
	roleId: "role-id");

Console.WriteLine($"Role {roleUsers.RoleName} has {roleUsers.UserCount} users:");
foreach (var user in roleUsers.Users)
{
	Console.WriteLine($"  - {user.DisplayName} ({user.Email})");
}
```

## Security Considerations

1. **Role Validation** - All role assignments are validated against existing roles
2. **Duplicate Prevention** - System prevents duplicate user-role assignments
3. **Role Deletion Protection** - Roles with assigned users cannot be deleted
4. **Admin-Only Access** - All authorization management is restricted to Admin role
5. **Audit Trail** - All role changes go through centralized service (can be logged)

## Views

### Authorization Management Views

1. **Authorization.cshtml** - User authorization overview
   - Displays all users with roles
   - Shows authorization level (Admin/Teacher/Student/User)
   - Quick edit access

2. **Roles.cshtml** - Role management overview
   - Lists all roles
   - Shows user count per role
   - Navigation to role details

3. **RoleDetail.cshtml** - Detailed role information
   - Shows all users in a role
   - Displays user details

## Configuration

Roles are automatically initialized in `Program.cs`:

```csharp
// Initialize default roles
var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

var roles = new[] { "Admin", "Teacher", "Student" };
foreach (var role in roles)
{
	if (!await roleManager.RoleExistsAsync(role))
	{
		await roleManager.CreateAsync(new IdentityRole(role));
	}
}
```

## Related Features

- **User Management** - Add, edit, delete users with role assignment
- **Teacher-Class Assignment** - Assign classes to teachers
- **Admin Dashboard** - Quick access to all admin features
- **User List** - View all users with current roles

## Future Enhancements

1. Add permission-based authorization (beyond roles)
2. Implement role hierarchy (parent-child roles)
3. Add audit logging for all role changes
4. Support dynamic role creation through UI
5. Add role descriptions and permissions
6. Implement role-based API endpoints
