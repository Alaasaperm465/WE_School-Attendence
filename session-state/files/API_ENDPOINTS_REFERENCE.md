# Admin Management API & Endpoints Reference

## Overview

The Admin Management system provides complete endpoints for managing users, roles, classes, and authorizations through both UI views and potential API integrations.

---

## 🔐 Authentication & Authorization

**All endpoints require:**
- User must be authenticated (logged in)
- User must have `Admin` role
- Enforced via `[Authorize(Roles = "Admin")]` attribute

**Protected by:**
- ASP.NET Identity authentication cookies
- Role-based access control in `AdminController`

---

## 📋 Admin Dashboard Endpoints

### **1. Admin Dashboard**

**GET /Admin**

Displays the main admin dashboard with quick navigation links.

**Response:**
- Status: `200 OK`
- View: `Admin/Index.cshtml`
- ViewModel: `AdminIndexViewModel`

**Data Returned:**
- Total user count
- Quick links to all admin features
- Overview cards for each module

**Example Flow:**
```
Admin user clicks "Admin" in navigation
→ GET /Admin
→ AdminController.Index()
→ Retrieves dashboard data
→ Renders Admin/Index.cshtml
```

---

## 👥 User Management Endpoints

### **2. List All Users**

**GET /Admin/Users**

Displays a paginated list of all users with their information.

**Response:**
- Status: `200 OK`
- View: `Admin/Users.cshtml`
- ViewModel: `List<UserListItemViewModel>`

**Data Displayed:**
```
┌─────────────────────────────────────────────────────┐
│ User ID | Name | Email | Role(s) | Actions |
├─────────────────────────────────────────────────────┤
│ user-1  | John Doe | john@ex.com | Teacher | Edit Delete |
│ user-2  | Jane Smith | jane@ex.com | Admin, Teacher | Edit Delete |
│ user-3  | Bob Jones | bob@ex.com | Student | Edit Delete |
└─────────────────────────────────────────────────────┘
```

**Functionality:**
- Sortable columns (name, email, role)
- Filter by role
- Quick action buttons
- Display current roles via badges

---

### **3. Create New User**

**GET /Admin/AddUser**

Displays form to create new user.

**Response:**
- Status: `200 OK`
- View: `Admin/UserForm.cshtml`
- Form State: Create mode

**Form Fields:**
```
├─ Full Name (required, text)
├─ Email (required, email)
├─ Username (required, text, unique)
├─ Password (required, min 8 chars, uppercase+digit+special)
├─ Confirm Password (required, must match password)
├─ Role Dropdown (required)
│  ├─ Admin
│  ├─ Teacher
│  └─ Student
└─ Create User Button
```

---

### **4. Create User (Submit)**

**POST /Admin/AddUser**

Processes user creation form submission.

**Request Body:**
```json
{
  "id": null,
  "userName": "john.doe",
  "email": "john.doe@example.com",
  "displayName": "John Doe",
  "password": "SecurePass123!",
  "confirmPassword": "SecurePass123!",
  "selectedRole": "Teacher"
}
```

**Response - Success:**
- Status: `302 Found` (Redirect)
- Location: `/Admin/Users`
- Message: "User created successfully"

**Response - Failure:**
- Status: `200 OK`
- View: `Admin/UserForm.cshtml`
- ModelState Errors:
  - "Email already exists"
  - "Password must contain uppercase, digit, and special character"
  - "Role does not exist"
  - Validation messages for each field

**Database Changes:**
1. Create record in `AspNetUsers` table
2. Hash password using ASP.NET Identity
3. Create record in `AspNetUserRoles` with selected role
4. Set `CreatedDate` timestamp

---

### **5. Edit Existing User**

**GET /Admin/EditUser/{id}**

Displays form to edit user information and roles.

**URL Parameters:**
- `id` (required): User ID (string, UUID format)

**Response - Success:**
- Status: `200 OK`
- View: `Admin/UserForm.cshtml`
- Form State: Edit mode
- Pre-filled with current user data

**Response - User Not Found:**
- Status: `404 Not Found`
- Error: "User not found"

**Form Fields (Edit Mode):**
```
├─ Full Name (required, text)
├─ Email (required, email)
├─ Username (readonly, cannot change)
├─ Current Role(s) Display (badges)
├─ New Role to Assign (dropdown, optional)
│  ├─ Select new role to add
│  ├─ Admin
│  ├─ Teacher
│  └─ Student
├─ Remove Role Buttons (for each current role)
└─ Update User Button
```

---

### **6. Update User (Submit)**

**POST /Admin/EditUser/{id}**

Processes user update form submission.

**URL Parameters:**
- `id` (required): User ID (string, UUID format)

**Request Body:**
```json
{
  "id": "user-123-uuid",
  "userName": "john.doe",
  "email": "john.doe@newdomain.com",
  "displayName": "John Michael Doe",
  "selectedRole": "Admin"
}
```

**Response - Success:**
- Status: `302 Found` (Redirect)
- Location: `/Admin/Users`
- Message: "User updated successfully"

**Response - Failure:**
- Status: `200 OK`
- View: `Admin/UserForm.cshtml`
- ModelState Errors for validation failures

**Database Changes:**
1. Update `AspNetUsers` record (email, DisplayName)
2. If role changed: Remove old role from `AspNetUserRoles`, add new role
3. Update `LastModifiedDate` timestamp

---

### **7. Delete User**

**POST /Admin/DeleteUser**

Deletes a user account permanently.

**Request Body:**
```json
{
  "userId": "user-123-uuid"
}
```

**Response - Success:**
- Status: `302 Found` (Redirect)
- Location: `/Admin/Users`
- Message: "User deleted successfully"

**Response - Failure:**
- Status: `400 Bad Request`
- Error: "User not found" or "Cannot delete user"

**Security Checks:**
- Verify current user is Admin
- Cannot delete own account (self-protection)
- Cannot delete SuperAdmin role user (if implemented)

**Database Changes:**
1. Delete all records from `AspNetUserRoles` for user
2. Delete record from `AspNetUsers`
3. All related data cascades delete via foreign keys

---

## 🔑 Admin Creation Endpoints

### **8. Create New Admin**

**GET /Admin/CreateAdmin**

Displays form to create new admin user.

**Response:**
- Status: `200 OK`
- View: `Admin/AdminForm.cshtml`

**Form Fields:**
```
├─ Full Name (required, text)
├─ Email (required, email, unique)
├─ Username (required, text, unique)
├─ Password (required, min 8 chars)
├─ Confirm Password (required, must match)
└─ Create Admin Button
```

**Note:** Role is automatically set to "Admin" - no role selection needed.

---

### **9. Create Admin (Submit)**

**POST /Admin/CreateAdmin**

Processes admin creation form submission.

**Request Body:**
```json
{
  "userName": "admin.new",
  "email": "admin.new@school.com",
  "displayName": "New Administrator",
  "password": "AdminPass123!",
  "confirmPassword": "AdminPass123!"
}
```

**Response - Success:**
- Status: `302 Found` (Redirect)
- Location: `/Admin/Users`
- Message: "Admin created successfully"

**Response - Failure:**
- Status: `200 OK`
- View: `Admin/AdminForm.cshtml`
- ModelState Errors

**Database Changes:**
1. Create `AspNetUsers` record
2. Create `AspNetUserRoles` record with "Admin" role (automatic)
3. Set CreatedDate timestamp

---

## 📚 Class Assignment Endpoints

### **10. Assign Classes to Teachers**

**GET /Admin/AssignClasses**

Displays interface to assign classes to teachers.

**Response:**
- Status: `200 OK`
- View: `Admin/AssignClasses.cshtml`
- ViewModel: `AssignClassesViewModel`

**Data Displayed:**
```
┌────────────────────────────────────────────────────────┐
│ Select Teacher: [Dropdown ▼]                           │
│                                                         │
│ Available Classes:              Current Assignments:   │
│ ☐ Class 1A                     ☑ Class 1A             │
│ ☐ Class 1B                     ☐ Class 2B             │
│ ☐ Class 2A                     ☑ Class 3C             │
│ ☐ Class 2B                                             │
│ ☐ Class 3C                     [Remove Selected] [+]   │
│                                                         │
│            [Update Assignments]                         │
└────────────────────────────────────────────────────────┘
```

**Functionality:**
- Teacher dropdown populated from all teachers
- Left side: Available classes (not assigned)
- Right side: Currently assigned classes
- Drag & drop or checkbox-based assignment
- Prevents duplicate assignments

---

### **11. Assign/Update Classes (Submit)**

**POST /Admin/AssignClasses**

Processes class assignment changes.

**Request Body:**
```json
{
  "teacherId": "teacher-123-uuid",
  "assignedClassIds": ["class-1a-id", "class-2b-id", "class-3c-id"]
}
```

**Response - Success:**
- Status: `302 Found` (Redirect)
- Location: `/Admin/AssignClasses`
- Message: "Classes assigned successfully"
- Updated assignment list displayed

**Response - Failure:**
- Status: `200 OK`
- View: `Admin/AssignClasses.cshtml`
- Errors:
  - "Teacher not found"
  - "One or more classes not found"
  - Duplicate assignment prevented

**Database Changes:**
1. Query `TeacherClass` for teacher's existing assignments
2. For each class to remove: Delete `TeacherClass` record
3. For each new class: Create `TeacherClass` record
4. Composite primary key (TeacherId, ClassId) prevents duplicates

**Data Flow:**
```
Administrator selects teacher + classes
↓
POST /Admin/AssignClasses
↓
AdminController validates input
↓
adminService.AssignClassToTeacherAsync()
↓
SchoolClassRepository updates TeacherClass table
↓
Redirect to assignment page
↓
Updated class list displayed
```

---

## 🔐 Authorization & Role Management Endpoints

### **12. View All User Authorizations**

**GET /Admin/Authorization**

Displays comprehensive view of all user-role relationships.

**Response:**
- Status: `200 OK`
- View: `Admin/Authorization.cshtml`
- ViewModel: `AuthorizationViewModel`

**Data Structure:**
```
┌─────────────────────────────────────────────────────────────────┐
│ User Authorization Matrix                                       │
├─────────────────────────────────────────────────────────────────┤
│ Name | Email | Roles | Authorization Level | Actions |
├─────────────────────────────────────────────────────────────────┤
│ John | john@ | Admin, Teacher | ADMINISTRATOR | Edit Delete |
│ Jane | jane@ | Teacher | EDUCATOR | Edit Delete |
│ Bob  | bob@  | Student | LEARNER | Edit Delete |
└─────────────────────────────────────────────────────────────────┘
```

**Features:**
- Color-coded role badges
- Authorization level indicators (Admin/Teacher/Student)
- Quick action buttons per user
- Filter by authorization level
- Search by name or email

---

### **13. View Roles Overview**

**GET /Admin/Roles**

Displays all roles and their user counts.

**Response:**
- Status: `200 OK`
- View: `Admin/Roles.cshtml`
- ViewModel: `List<RoleItemViewModel>`

**Card Layout:**
```
┌──────────────────┐  ┌──────────────────┐  ┌──────────────────┐
│ Admin Role       │  │ Teacher Role     │  │ Student Role     │
├──────────────────┤  ├──────────────────┤  ├──────────────────┤
│ Total Users: 2   │  │ Total Users: 15  │  │ Total Users: 450 │
│                  │  │                  │  │                  │
│ [View Details]   │  │ [View Details]   │  │ [View Details]   │
│ [Create Role]    │  │ [Delete Role]    │  │ [Delete Role]    │
└──────────────────┘  └──────────────────┘  └──────────────────┘
```

**Functionality:**
- Shows all system roles
- User count per role
- Link to view users in each role
- Create/delete role options (if applicable)

---

### **14. View Role Details**

**GET /Admin/RoleDetail/{roleId}**

Displays all users assigned to a specific role.

**URL Parameters:**
- `roleId` (required): Role ID (string, UUID format)

**Response:**
- Status: `200 OK`
- View: `Admin/RoleDetail.cshtml`
- ViewModel: `RoleDetailViewModel`

**Data Displayed:**
```
Role: Teacher (ID: role-456-uuid)

┌───────────────────────────────────────────────────────┐
│ Users Assigned to Teacher Role (15 users)             │
├───────────────────────────────────────────────────────┤
│ # | Name | Email | Added Date | Actions |
├───────────────────────────────────────────────────────┤
│ 1 | John Doe | john@ex.com | 2024-01-15 | Remove |
│ 2 | Jane Smith | jane@ex.com | 2024-02-20 | Remove |
│ 3 | Bob Jones | bob@ex.com | 2024-03-10 | Remove |
│ ... |
└───────────────────────────────────────────────────────┘

[Back to Roles]
```

---

### **15. Assign Role to User**

**POST /Admin/AssignRole**

Assigns an additional role to a user.

**Request Body:**
```json
{
  "userId": "user-123-uuid",
  "roleName": "Admin"
}
```

**Response - Success:**
- Status: `200 OK` (or `302 Found` redirect)
- Message: "Role assigned successfully"
- Updated user roles displayed

**Response - Failure:**
- Status: `400 Bad Request`
- Errors:
  - "User not found"
  - "Role does not exist"
  - "User already has this role"

**Database Changes:**
1. Verify user exists in `AspNetUsers`
2. Verify role exists in `AspNetRoles`
3. Check if record already exists in `AspNetUserRoles`
4. Create new `AspNetUserRoles` record (if not duplicate)

**Example Flow:**
```
Admin clicks "Assign Role" on user detail page
→ Selects "Admin" from role dropdown
→ POST /Admin/AssignRole
→ RoleAuthorizationService.AssignRoleToUserAsync()
→ Database adds user-role pair
→ Success message displayed
→ User now has "Admin, Teacher" roles
```

---

### **16. Remove Role from User**

**POST /Admin/RemoveRole**

Removes a specific role from a user.

**Request Body:**
```json
{
  "userId": "user-123-uuid",
  "roleName": "Teacher"
}
```

**Response - Success:**
- Status: `200 OK` (or `302 Found` redirect)
- Message: "Role removed successfully"
- Updated user roles displayed

**Response - Failure:**
- Status: `400 Bad Request`
- Errors:
  - "User not found"
  - "Role does not exist"
  - "User does not have this role"
  - "Cannot remove last role" (if enforced)

**Database Changes:**
1. Verify user exists
2. Verify user has role
3. Delete record from `AspNetUserRoles`
4. User loses permissions associated with role

**Security Note:**
- Cannot remove Admin role if user is last admin
- Cannot remove role that leaves user with no roles (optional)

---

## 📊 Data Transfer Objects (DTOs)

### **UserDto**
```csharp
public record UserDto(
	string Id,
	string Email,
	string UserName,
	string DisplayName,
	string? SelectedRole = null
);
```

### **UserRoleAssignmentDto**
```csharp
public record UserRoleAssignmentDto(
	string UserId,
	string UserName,
	string Email,
	string DisplayName,
	IReadOnlyList<string> Roles
);
```

### **UserAuthorizationDto**
```csharp
public record UserAuthorizationDto(
	string UserId,
	string UserName,
	string Email,
	string DisplayName,
	IReadOnlyList<string> Roles,  // e.g., ["Admin", "Teacher"]
	bool IsAdmin,
	bool IsTeacher,
	bool IsStudent
);
```

### **RoleUserAssignmentDto**
```csharp
public record RoleUserAssignmentDto(
	string RoleId,
	string RoleName,
	int UserCount,
	IReadOnlyList<UserRoleAssignmentDto> Users
);
```

### **RoleDto**
```csharp
public record RoleDto(
	string Id,
	string Name,
	int UserCount
);
```

---

## 🔄 HTTP Status Codes Reference

| Code | Meaning | Common Causes |
|------|---------|---------------|
| 200 | OK | Form displayed, successful GET |
| 302 | Found (Redirect) | Successful POST, redirecting to list |
| 400 | Bad Request | Validation error, missing required field |
| 401 | Unauthorized | User not logged in |
| 403 | Forbidden | User lacks Admin role |
| 404 | Not Found | Resource (user, role) doesn't exist |
| 500 | Server Error | Unexpected exception during processing |

---

## 🧪 Testing the Endpoints

### **Using Postman or cURL**

**1. Get Admin Dashboard**
```bash
curl -X GET "https://localhost:7001/Admin" \
  -H "Cookie: .AspNetCore.Identity.Application=<auth-cookie>"
```

**2. Create New User**
```bash
curl -X POST "https://localhost:7001/Admin/AddUser" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -H "Cookie: .AspNetCore.Identity.Application=<auth-cookie>" \
  -d "userName=testuser&email=test@ex.com&displayName=Test User&password=TestPass123!&confirmPassword=TestPass123!&selectedRole=Teacher"
```

**3. List All Users**
```bash
curl -X GET "https://localhost:7001/Admin/Users" \
  -H "Cookie: .AspNetCore.Identity.Application=<auth-cookie>"
```

**4. Assign Role**
```bash
curl -X POST "https://localhost:7001/Admin/AssignRole" \
  -H "Content-Type: application/json" \
  -H "Cookie: .AspNetCore.Identity.Application=<auth-cookie>" \
  -d '{"userId":"user-123","roleName":"Admin"}'
```

---

## 🔒 Security Considerations

### **What's Protected**
- ✅ All endpoints require Admin role
- ✅ Password hashed using ASP.NET Identity
- ✅ CSRF protection on POST requests
- ✅ SQL injection prevention (Entity Framework Core)
- ✅ Composite key prevents duplicate role assignments

### **What's NOT Protected** (Consider Adding)
- ⚠️ No audit logging of changes
- ⚠️ No rate limiting
- ⚠️ No two-factor authentication enforced
- ⚠️ No permission-based authorization (only role-based)

---

## 🚀 Integration Examples

### **Example 1: Create User with Role via Code**

```csharp
var userDto = new UserDto(
	Id: string.Empty,
	Email: "teacher@school.com",
	UserName: "teacher.one",
	DisplayName: "Teacher One",
	SelectedRole: "Teacher"
);

var result = await adminService.CreateUserAsync(
	userDto,
	"Password123!",
	"Teacher"
);

if (result.Succeeded)
{
	Console.WriteLine("User created successfully");
}
```

### **Example 2: Assign Multiple Roles**

```csharp
var user = await userManager.FindByIdAsync(userId);

// Add Admin role
await roleAuthorizationService.AssignRoleToUserAsync(userId, "Admin");

// User now has: Teacher + Admin roles
var auth = await roleAuthorizationService.GetUserAuthorizationAsync(userId);
Console.WriteLine($"Roles: {string.Join(", ", auth.Roles)}"); // Teacher, Admin
```

### **Example 3: Check Authorization Before Action**

```csharp
if (await roleAuthorizationService.IsUserInRoleAsync(userId, "Admin"))
{
	// Allow admin operation
}
else
{
	return Unauthorized("Only admins can perform this action");
}
```

---

## 📋 Endpoint Summary Table

| # | Endpoint | Method | Purpose | Auth |
|---|----------|--------|---------|------|
| 1 | /Admin | GET | Dashboard | Admin |
| 2 | /Admin/Users | GET | List users | Admin |
| 3 | /Admin/AddUser | GET | Create user form | Admin |
| 4 | /Admin/AddUser | POST | Create user | Admin |
| 5 | /Admin/EditUser/{id} | GET | Edit user form | Admin |
| 6 | /Admin/EditUser/{id} | POST | Update user | Admin |
| 7 | /Admin/DeleteUser | POST | Delete user | Admin |
| 8 | /Admin/CreateAdmin | GET | Create admin form | Admin |
| 9 | /Admin/CreateAdmin | POST | Create admin | Admin |
| 10 | /Admin/AssignClasses | GET | Assign classes form | Admin |
| 11 | /Admin/AssignClasses | POST | Update assignments | Admin |
| 12 | /Admin/Authorization | GET | View authorizations | Admin |
| 13 | /Admin/Roles | GET | View roles overview | Admin |
| 14 | /Admin/RoleDetail/{id} | GET | View role users | Admin |
| 15 | /Admin/AssignRole | POST | Assign role | Admin |
| 16 | /Admin/RemoveRole | POST | Remove role | Admin |

---

**Documentation Status:** ✅ Complete  
**Last Updated:** 2025  
**API Version:** 1.0  
**Framework:** ASP.NET Core
