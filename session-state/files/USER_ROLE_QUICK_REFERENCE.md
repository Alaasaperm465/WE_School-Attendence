# User-Role Authorization Quick Reference

## Database Relationships

### Key Junction Table: AspNetUserRoles

The relationship between users and roles is established through the `AspNetUserRoles` junction table:

| UserId | RoleId |
|--------|--------|
| user-123 | admin-role-id |
| user-123 | teacher-role-id |
| user-456 | teacher-role-id |
| user-789 | student-role-id |

**This table ensures:**
- ✓ One user can have multiple roles
- ✓ One role can be assigned to multiple users
- ✓ Prevents duplicate assignments (Composite Primary Key: UserId + RoleId)

## Service Methods Quick Reference

### IRoleAuthorizationService

#### Query Methods
```csharp
// Get user authorization info
UserAuthorizationDto user = await roleAuthorizationService.GetUserAuthorizationAsync(userId);

// Get all users authorization
List<UserAuthorizationDto> allUsers = await roleAuthorizationService.GetAllUsersAuthorizationAsync();

// Check if user has role
bool isAdmin = await roleAuthorizationService.IsUserInRoleAsync(userId, "Admin");

// Check multiple roles (ANY)
bool canTeach = await roleAuthorizationService.UserHasAnyRoleAsync(userId, "Teacher", "Admin");

// Check multiple roles (ALL)
bool isSuperTeacher = await roleAuthorizationService.UserHasAllRolesAsync(userId, "Teacher", "Admin");
```

#### Assignment Methods
```csharp
// Assign single role
var result = await roleAuthorizationService.AssignRoleToUserAsync(userId, "Teacher");

// Remove single role
var result = await roleAuthorizationService.RemoveRoleFromUserAsync(userId, "Student");

// Set complete role set (removes others)
var result = await roleAuthorizationService.SetUserRolesAsync(userId, new[] { "Teacher", "Admin" });

// Remove all roles
var result = await roleAuthorizationService.RemoveAllRolesFromUserAsync(userId);
```

#### Reporting Methods
```csharp
// Get all users with roles
List<UserRoleAssignmentDto> assignments = await roleAuthorizationService.GetUserRoleAssignmentsAsync();

// Get users in a role
RoleUserAssignmentDto role = await roleAuthorizationService.GetRoleUsersAsync(roleId);
// Returns: RoleId, RoleName, UserCount, Users[]

// Get all roles with users
List<RoleUserAssignmentDto> allRoles = await roleAuthorizationService.GetAllRolesWithUsersAsync();
```

## Admin Controller Actions

### Authorization Management Endpoints

| Action | Method | URL | Purpose |
|--------|--------|-----|---------|
| Index | GET | /Admin | Main dashboard |
| Authorization | GET | /Admin/Authorization | View all user authorizations |
| Roles | GET | /Admin/Roles | View all roles |
| RoleDetail | GET | /Admin/RoleDetail/{roleId} | View users in specific role |
| AssignRole | POST | /Admin/AssignRole | Assign role to user |
| RemoveRole | POST | /Admin/RemoveRole | Remove role from user |
| Users | GET | /Admin/Users | View all users |
| EditUser | GET/POST | /Admin/EditUser/{id} | Edit user and roles |

## Checking Authorization in Code

### In Controller Actions
```csharp
// Using Service
var auth = await roleAuthorizationService.GetUserAuthorizationAsync(userId);
if (auth?.IsAdmin == true)
{
	// User is admin
}

// Using UserManager directly
var user = await userManager.FindByIdAsync(userId);
bool isTeacher = await userManager.IsInRoleAsync(user, "Teacher");
```

### In Views (Razor)
```html
<!-- Check current user role -->
@if (User.IsInRole("Admin"))
{
	<div>Only admins see this</div>
}

<!-- Show roles for user -->
@if (User.IsInRole("Admin") || User.IsInRole("Teacher"))
{
	<div>Admins and Teachers see this</div>
}
```

### Using Authorize Attribute
```csharp
// Require Admin role
[Authorize(Roles = "Admin")]
public async Task<IActionResult> ManageUsers() { }

// Require any of multiple roles
[Authorize(Roles = "Admin,Teacher")]
public async Task<IActionResult> ClassDashboard() { }
```

## Available Roles

| Role | Purpose | Features |
|------|---------|----------|
| **Admin** | System administrator | Manage users, roles, teachers, classes |
| **Teacher** | Educator | Manage classes, record attendance |
| **Student** | Learner | View own information |

## User Authorization Info DTO

```csharp
public record UserAuthorizationDto(
	string UserId,
	string UserName,
	string Email,
	string DisplayName,
	IReadOnlyList<string> Roles,  // e.g., ["Teacher", "Admin"]
	bool IsAdmin,                  // true if "Admin" in Roles
	bool IsTeacher,                // true if "Teacher" in Roles
	bool IsStudent                 // true if "Student" in Roles
);
```

## API Response Examples

### Get User Authorization
```json
{
  "userId": "user-123",
  "userName": "john.doe",
  "email": "john@example.com",
  "displayName": "John Doe",
  "roles": ["Teacher", "Admin"],
  "isAdmin": true,
  "isTeacher": true,
  "isStudent": false
}
```

### Get Role with Users
```json
{
  "roleId": "role-456",
  "roleName": "Teacher",
  "userCount": 5,
  "users": [
	{
	  "id": "user-123",
	  "userName": "john.doe",
	  "email": "john@example.com",
	  "displayName": "John Doe",
	  "role": "Teacher"
	},
	// ... more users
  ]
}
```

## Common Use Cases

### 1. Add User with Specific Role
```csharp
// Create user (AdminService)
var userDto = new UserDto(string.Empty, email, email, displayName, "Teacher");
var result = await adminService.CreateUserAsync(userDto, password, "Teacher");

// Or assign role after creation
var assignResult = await roleAuthorizationService.AssignRoleToUserAsync(userId, "Teacher");
```

### 2. Promote User to Admin
```csharp
// Add Admin role (user keeps existing roles)
var result = await roleAuthorizationService.AssignRoleToUserAsync(userId, "Admin");
```

### 3. Change User Role
```csharp
// Set to only Teacher role
var result = await roleAuthorizationService.SetUserRolesAsync(userId, new[] { "Teacher" });
```

### 4. Restrict Admin Features
```csharp
[Authorize(Roles = "Admin")]
public sealed class AdminController : Controller
{
	// All actions require Admin role
}
```

### 5. Check Authorization Before Action
```csharp
bool canAccess = await roleAuthorizationService.IsUserInRoleAsync(userId, "Admin");
if (!canAccess)
{
	return Unauthorized();
}
```

## Dependency Injection

The services are automatically registered in `BAL/DependencyInjection.cs`:

```csharp
services.AddScoped<IAdminService, AdminService>();
services.AddScoped<IRoleAuthorizationService, RoleAuthorizationService>();
```

Inject into controllers:
```csharp
public sealed class AdminController(
	IAdminService adminService,
	IRoleAuthorizationService roleAuthorizationService,
	UserManager<ApplicationUser> userManager,
	RoleManager<IdentityRole> roleManager)
{
	// Use services
}
```

## Error Handling

```csharp
var result = await roleAuthorizationService.AssignRoleToUserAsync(userId, roleName);

if (!result.Succeeded)
{
	foreach (var error in result.Errors)
	{
		Console.WriteLine($"Error: {error.Description}");
	}
}
```

Common errors:
- "User not found."
- "Role '{roleName}' does not exist."
- "User is already in role '{roleName}'."
- "User is not in role '{roleName}'."
- "Cannot delete role. It has {count} user(s) assigned."

## Views and UI

### Authorization View
- **Path:** `We School/Views/Admin/Authorization.cshtml`
- **Shows:** All users with their roles and authorization levels
- **Features:** Edit roles link, role badges, authorization level indicators

### Roles View
- **Path:** `We School/Views/Admin/Roles.cshtml`
- **Shows:** All roles with user count
- **Features:** Card layout, quick access to role details

### Role Detail View
- **Path:** `We School/Views/Admin/RoleDetail.cshtml`
- **Shows:** Users assigned to specific role
- **Features:** Table of users, role name and ID

## Navigation in Admin Panel

```
Admin Dashboard (Index)
├── Manage Users
│   └── Edit User → Edit Roles
├── Authorization → Edit Roles
├── Role Management (Roles)
│   └── View Users (RoleDetail)
└── Assign Classes to Teacher
```
