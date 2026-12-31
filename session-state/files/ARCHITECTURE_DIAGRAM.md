# Admin Management System - Architecture Diagram

## 🏗️ System Architecture Overview

```
┌────────────────────────────────────────────────────────────────────────┐
│                       PRESENTATION LAYER (Views)                       │
│  ┌──────────────┬──────────────┬──────────────┬──────────────────────┐ │
│  │ Admin Index  │ Users List   │ User Form    │ Authorization View   │ │
│  │  (Dashboard) │ (CRUD)       │ (Add/Edit)   │ (Role Assignments)   │ │
│  │              │              │              │                      │ │
│  │ Admin Form   │ Assign       │ Roles View   │ Role Detail          │ │
│  │ (Create      │ Classes      │ (All Roles)  │ (Users in Role)      │ │
│  │  Admin)      │ (Mgmt)       │              │                      │ │
│  └──────────────┴──────────────┴──────────────┴──────────────────────┘ │
│                                     ↓                                    │
│         All Views use Bootstrap CSS + Project Styling                   │
│         All Views support English/Arabic Localization                   │
└────────────────────────────────────────────────────────────────────────┘
									  ↓
┌────────────────────────────────────────────────────────────────────────┐
│               CONTROLLER LAYER (Request Handlers)                       │
│  ┌────────────────────────────────────────────────────────────────┐    │
│  │                      AdminController                           │    │
│  │  ┌────────────────────────────────────────────────────────┐   │    │
│  │  │ Actions (20+):                                         │   │    │
│  │  │  • Index()                - Dashboard                 │   │    │
│  │  │  • Users() / AddUser() / EditUser() / DeleteUser()    │   │    │
│  │  │  • CreateAdmin()                                       │   │    │
│  │  │  • AssignClasses()       - Teacher class mgmt         │   │    │
│  │  │  • Authorization()       - View user authorizations   │   │    │
│  │  │  • Roles()               - View all roles             │   │    │
│  │  │  • RoleDetail()          - View users in role         │   │    │
│  │  │  • AssignRole()          - Assign role to user        │   │    │
│  │  │  • RemoveRole()          - Remove role from user      │   │    │
│  │  └────────────────────────────────────────────────────────┘   │    │
│  │                                                                │    │
│  │  Attributes:                                                   │    │
│  │  [Authorize(Roles = "Admin")]  - Protects all endpoints      │    │
│  │  [ValidateAntiForgeryToken]    - CSRF protection on POST    │    │
│  └────────────────────────────────────────────────────────────────┘    │
│                                                                         │
│  ViewModels:                                                           │
│  • AdminIndexViewModel              • RoleItemViewModel                │
│  • UserListItemViewModel            • RoleDetailViewModel              │
│  • UserAuthorizationItemViewModel   • AssignClassesViewModel           │
│  • AuthorizationViewModel                                              │
└────────────────────────────────────────────────────────────────────────┘
									  ↓
┌────────────────────────────────────────────────────────────────────────┐
│                 BUSINESS LOGIC LAYER (BAL - Services)                  │
│  ┌──────────────────────────────────────────────────────────────────┐  │
│  │                         AdminService                             │  │
│  │  Interface: IAdminService                                        │  │
│  │  ┌────────────────────────────────────────────────────────────┐  │  │
│  │  │ User Management:                                           │  │  │
│  │  │  • CreateUserAsync()                                       │  │  │
│  │  │  • CreateAdminAsync()                                      │  │  │
│  │  │  • GetAllUsersAsync()                                      │  │  │
│  │  │  • GetUserByIdAsync()                                      │  │  │
│  │  │  • UpdateUserAsync()                                       │  │  │
│  │  │  • DeleteUserAsync()                                       │  │  │
│  │  │                                                             │  │  │
│  │  │ Teacher Management:                                        │  │  │
│  │  │  • GetAllTeachersAsync()                                   │  │  │
│  │  │  • GetTeacherClassesAsync()                                │  │  │
│  │  │  • AssignClassToTeacherAsync()                             │  │  │
│  │  │  • RemoveClassFromTeacherAsync()                           │  │  │
│  │  └────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────┘  │
│                                                                         │
│  ┌──────────────────────────────────────────────────────────────────┐  │
│  │                   RoleAuthorizationService                       │  │
│  │  Interface: IRoleAuthorizationService                            │  │
│  │  ┌────────────────────────────────────────────────────────────┐  │  │
│  │  │ Authorization Queries:                                     │  │  │
│  │  │  • GetUserAuthorizationAsync()                             │  │  │
│  │  │  • GetAllUsersAuthorizationAsync()                         │  │  │
│  │  │  • IsUserInRoleAsync()                                     │  │  │
│  │  │  • UserHasAnyRoleAsync()                                   │  │  │
│  │  │  • UserHasAllRolesAsync()                                  │  │  │
│  │  │                                                             │  │  │
│  │  │ Role Assignment:                                           │  │  │
│  │  │  • AssignRoleToUserAsync()                                 │  │  │
│  │  │  • RemoveRoleFromUserAsync()                               │  │  │
│  │  │  • SetUserRolesAsync()                                     │  │  │
│  │  │  • RemoveAllRolesFromUserAsync()                           │  │  │
│  │  │                                                             │  │  │
│  │  │ Role Reporting:                                            │  │  │
│  │  │  • GetRoleUsersAsync()                                     │  │  │
│  │  │  • GetAllRolesWithUsersAsync()                             │  │  │
│  │  │  • CreateRoleAsync()                                       │  │  │
│  │  │  • DeleteRoleAsync()                                       │  │  │
│  │  └────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────┘  │
│                                                                         │
│  Other Services (Injected):                                            │
│  • ISchoolClassService     - Class information queries                 │
│  • UserManager<ApplicationUser> - ASP.NET Identity user mgmt          │
│  • RoleManager<IdentityRole>    - ASP.NET Identity role mgmt          │
│  • IStringLocalizer             - Localization support                 │
└────────────────────────────────────────────────────────────────────────┘
									  ↓
┌────────────────────────────────────────────────────────────────────────┐
│                 DATA ACCESS LAYER (DAL - Repositories)                 │
│  ┌──────────────────────────────────────────────────────────────────┐  │
│  │                         UserRepository                           │  │
│  │  Interface: IUserRepository                                      │  │
│  │  • GetByIdAsync()      - Get user by ID                         │  │
│  │  • GetByEmailAsync()   - Get user by email                      │  │
│  │  • GetAllAsync()       - List all users                         │  │
│  │  • CreateAsync()       - Create new user                        │  │
│  │  • UpdateAsync()       - Update user                            │  │
│  │  • DeleteAsync()       - Delete user                            │  │
│  └──────────────────────────────────────────────────────────────────┘  │
│                                                                         │
│  ┌──────────────────────────────────────────────────────────────────┐  │
│  │                   SchoolClassRepository                          │  │
│  │  Interface: ISchoolClassRepository                               │  │
│  │  • GetAsync()          - Get single class                       │  │
│  │  • GetAllAsync()       - List all classes                       │  │
│  │  • GetStudentsAsync()  - Get students in class                  │  │
│  │  • Update()            - Update class                           │  │
│  └──────────────────────────────────────────────────────────────────┘  │
│                                                                         │
│  Other Repositories:                                                   │
│  • ISchoolClassRepository (Extended)                                   │
│  • TeacherRepository (Existing)                                        │
└────────────────────────────────────────────────────────────────────────┘
									  ↓
┌────────────────────────────────────────────────────────────────────────┐
│               ENTITY FRAMEWORK CORE (ORM & DbContext)                   │
│  ┌──────────────────────────────────────────────────────────────────┐  │
│  │                      ApplicationDbContext                        │  │
│  │  DbSets:                                                         │  │
│  │  • Users (AspNetUsers table)                                    │  │
│  │  • Roles (AspNetRoles table)                                    │  │
│  │  • UserRoles (AspNetUserRoles junction table)                   │  │
│  │  • Classes (SchoolClass table)                                  │  │
│  │  • TeacherClasses (TeacherClass junction table)                 │  │
│  │  • Teachers (Teacher table)                                      │  │
│  │  • Students (Student table)                                      │  │
│  │  • Attendance (Existing)                                         │  │
│  │  • Other existing entities                                       │  │
│  │                                                                   │  │
│  │  Relationships:                                                  │  │
│  │  • One User has Many UserRoles                                  │  │
│  │  • One Role has Many UserRoles                                  │  │
│  │  • One Teacher has Many TeacherClasses                          │  │
│  │  • One Class has Many TeacherClasses                            │  │
│  └──────────────────────────────────────────────────────────────────┘  │
└────────────────────────────────────────────────────────────────────────┘
									  ↓
┌────────────────────────────────────────────────────────────────────────┐
│                           SQL DATABASE                                  │
│  ┌──────────────────────────────────────────────────────────────────┐  │
│  │ AspNetUsers Table (Identity)                                     │  │
│  │  PK: Id (UUID)  │ UserName | Email | PasswordHash | ...         │  │
│  │                                                                   │  │
│  │ AspNetRoles Table (Identity)                                     │  │
│  │  PK: Id (UUID)  │ Name (Admin/Teacher/Student) | NormalizedName  │  │
│  │                                                                   │  │
│  │ AspNetUserRoles Table (Identity - Junction)                      │  │
│  │  PK: (UserId, RoleId) | Composite Foreign Keys                  │  │
│  │  Prevents duplicate user-role pairs                              │  │
│  │                                                                   │  │
│  │ TeacherClass Table (Existing - Junction)                         │  │
│  │  PK: (TeacherId, ClassId) | Composite Foreign Keys              │  │
│  │  Prevents duplicate teacher-class pairs                          │  │
│  │                                                                   │  │
│  │ SchoolClass Table (Existing)                                     │  │
│  │  PK: ClassId (Int) | ClassName | Description | ...              │  │
│  │                                                                   │  │
│  │ Teacher Table (Existing)                                         │  │
│  │  PK: TeacherId (UUID) | FirstName | LastName | UserId(FK) | ... │  │
│  │                                                                   │  │
│  │ Student Table (Existing)                                         │  │
│  │  PK: StudentId (UUID) | FirstName | LastName | UserId(FK) | ... │  │
│  │                                                                   │  │
│  │ Other existing tables: Attendance, Schedules, etc.               │  │
│  └──────────────────────────────────────────────────────────────────┘  │
└────────────────────────────────────────────────────────────────────────┘
```

---

## 🔄 Data Flow: User-Role Assignment

```
						BROWSER
						   ↓
					[User submits form]
						   ↓
					 HTTP POST Request
					/Admin/EditUser/123
						   ↓
		 ┌────────────────────────────────────┐
		 │      AdminController.EditUser()    │
		 │  • Receives FormModel              │
		 │  • Validates ModelState            │
		 │  • Extracts user ID and role       │
		 └────────────────────────────────────┘
						   ↓
		 ┌────────────────────────────────────┐
		 │      AdminService.UpdateUserAsync()│
		 │  • Calls UserManager.UpdateAsync() │
		 │  • User updated in database        │
		 └────────────────────────────────────┘
						   ↓
		 ┌────────────────────────────────────┐
		 │  RoleAuthorizationService          │
		 │  .AssignRoleToUserAsync()          │
		 │  • Verifies user exists            │
		 │  • Verifies role exists            │
		 │  • Checks for duplicates           │
		 └────────────────────────────────────┘
						   ↓
		 ┌────────────────────────────────────┐
		 │   UserManager.AddToRoleAsync()     │
		 │  (ASP.NET Identity)                │
		 │  • Creates AspNetUserRoles record  │
		 │  • Composite key validation        │
		 └────────────────────────────────────┘
						   ↓
		 ┌────────────────────────────────────┐
		 │   Entity Framework Core            │
		 │  • Tracks changes to DbContext     │
		 │  • Builds SQL INSERT statement     │
		 └────────────────────────────────────┘
						   ↓
		 ┌────────────────────────────────────┐
		 │      SQL Server Database           │
		 │  INSERT INTO AspNetUserRoles       │
		 │  VALUES (@UserId, @RoleId)        │
		 │  • Composite key enforces          │
		 │    duplicate prevention            │
		 └────────────────────────────────────┘
						   ↓
		 ┌────────────────────────────────────┐
		 │   Service returns IdentityResult   │
		 │  • Succeeded: true/false           │
		 │  • Errors: List<string>            │
		 └────────────────────────────────────┘
						   ↓
		 ┌────────────────────────────────────┐
		 │      AdminController receives      │
		 │      result and checks success     │
		 └────────────────────────────────────┘
						   ↓
			  [Success/Failure Response]
						   ↓
					   BROWSER
			[Displays success message or errors]
						   ↓
			  [Updates user role display]
```

---

## 🔐 Authorization Flow

```
						BROWSER
					[User accesses /Admin]
						   ↓
					HTTP GET Request
						/Admin
						   ↓
		 ┌────────────────────────────────────┐
		 │   ASP.NET Core Middleware          │
		 │  • Checks authentication cookie    │
		 │  • Extracts user identity          │
		 │  • Creates User.Identity           │
		 └────────────────────────────────────┘
						   ↓
		 ┌────────────────────────────────────┐
		 │   [Authorize(Roles = "Admin")]     │
		 │   Attribute on AdminController     │
		 │  • Checks if User.IsInRole("Admin")│
		 │  • Queries AspNetUserRoles table   │
		 │  • Verifies "Admin" role assigned  │
		 └────────────────────────────────────┘
						   ↓
					┌─────────┴──────────┐
					│                    │
			  [Has Admin Role]    [No Admin Role]
					│                    │
					↓                    ↓
		 ┌──────────────────┐  ┌────────────────┐
		 │  Continue to     │  │  Return 403    │
		 │  Action          │  │  Forbidden     │
		 └──────────────────┘  └────────────────┘
					│                    │
					└─────────┬──────────┘
							  ↓
						  BROWSER
```

---

## 📊 Database Relationships Diagram

```
┌──────────────────────────┐
│      AspNetUsers         │
├──────────────────────────┤
│ Id (PK, UUID)            │
│ UserName (string)        │
│ Email (string)           │
│ NormalizedEmail          │
│ PasswordHash             │
│ PhoneNumber              │
│ SecurityStamp            │
│ ConcurrencyStamp         │
│ EmailConfirmed           │
│ PhoneNumberConfirmed     │
│ TwoFactorEnabled         │
│ LockoutEnd               │
│ LockoutEnabled           │
│ AccessFailedCount        │
│ CreatedDate              │
│ LastModifiedDate         │
└──────────────────────────┘
			│ (1)
			│ Foreign Key Id
			│
	 ┌──────┴─────┐
	 │             │
 (Many)         (Many)
	 │             │
	 │             └──────────────┐
	 │                            │
	 ↓                            ↓
┌──────────────────────┐  ┌──────────────────────┐
│ AspNetUserRoles      │  │ Teacher              │
│ (Junction Table)     │  ├──────────────────────┤
├──────────────────────┤  │ TeacherId (PK, UUID) │
│ UserId (FK)   ┌──┐   │  │ FirstName            │
│ RoleId (FK) ──┤  │   │  │ LastName             │
│              └──┘   │  │ Email                │
│ Composite PK:       │  │ UserId (FK) ─────┐  │
│ (UserId, RoleId)    │  │                   │  │
└──────────────────────┘  │ AcademicQualif.  │  │
		 ↑                │ ExperienceYears  │  │
		 │ (1)            │ Specialization   │  │
		 │                │ Salary           │  │
		 │ Foreign Key    │ Dept.            │  │
	  RoleId             │ CreatedDate      │  │
		 │                │ LastModifiedDate │  │
	(1)  │                └──────────────────┘  │
		 │                         │            │
	┌────┴────────┐                │            │
	│             │                └────────┐   │
	↓             ↓                        (1) │
┌──────────────────────┐                      │
│    AspNetRoles       │   ┌──────────────────┘
├──────────────────────┤   │
│ Id (PK, UUID)        │   │
│ Name (string)        │   │ (Many)
│ ├─ "Admin"           │   │
│ ├─ "Teacher"         │   │
│ └─ "Student"         │   ↓
│ NormalizedName       │
│ ConcurrencyStamp     │   ┌──────────────────────┐
└──────────────────────┘   │ TeacherClass         │
						   │ (Junction Table)     │
						   ├──────────────────────┤
						   │ TeacherId (FK) ──┐   │
						   │ ClassId (FK) ────┼─┐ │
						   │ Composite PK:    │ │ │
						   │ (TeacherId,      │ │ │
						   │  ClassId)        │ │ │
						   └──────────────────┼─┼─┘
											  │ │
								   (1)        │ │
								   ┌──────────┘ │
								   │            │
								   ↓        (1) │
						   ┌──────────────┐    │
						   │ SchoolClass  │    │
						   ├──────────────┤    │
						   │ ClassId (PK) │◄───┘
						   │ ClassName    │
						   │ Description  │
						   │ MaxStudents  │
						   │ Location     │
						   │ TimeStart    │
						   │ TimeEnd      │
						   │ CreatedDate  │
						   └──────────────┘
								   │
						   (Many)  │
								   │
								   ↓
						   ┌──────────────┐
						   │ Student      │
						   ├──────────────┤
						   │ StudentId    │
						   │ FirstName    │
						   │ LastName     │
						   │ Email        │
						   │ UserId (FK)  │
						   │ ClassId (FK) │
						   │ ...          │
						   └──────────────┘
```

---

## 🚀 Dependency Injection Setup

```
Program.cs
│
├─ services.AddScoped<IAdminService, AdminService>()
│
├─ services.AddScoped<IRoleAuthorizationService, RoleAuthorizationService>()
│
├─ services.AddScoped<IUserRepository, UserRepository>()
│
├─ services.AddScoped<ISchoolClassService, SchoolClassService>()
│
├─ services.AddScoped<ISchoolClassRepository, SchoolClassRepository>()
│
├─ services.AddIdentity<ApplicationUser, IdentityRole>()
│   .AddEntityFrameworkStores<ApplicationDbContext>()
│   .AddDefaultTokenProviders()
│
└─ services.AddDbContext<ApplicationDbContext>(...)
   │
   └─ [On app startup, roles are initialized:
	   Admin, Teacher, Student]
```

---

## 🔄 Service Dependency Chain

```
AdminController
│
├─ IAdminService
│  ├─ IUserRepository
│  │  └─ ApplicationDbContext (EF Core)
│  ├─ ISchoolClassService
│  │  ├─ ISchoolClassRepository
│  │  │  └─ ApplicationDbContext (EF Core)
│  │  └─ ApplicationDbContext (EF Core)
│  ├─ UserManager<ApplicationUser> (Identity)
│  │  └─ IUserStore<ApplicationUser>
│  │     └─ ApplicationDbContext (EF Core)
│  ├─ RoleManager<IdentityRole> (Identity)
│  │  └─ IRoleStore<IdentityRole>
│  │     └─ ApplicationDbContext (EF Core)
│  └─ IStringLocalizer<SharedResource>
│
└─ IRoleAuthorizationService
   ├─ UserManager<ApplicationUser> (Identity)
   │  └─ ApplicationDbContext (EF Core)
   ├─ RoleManager<IdentityRole> (Identity)
   │  └─ ApplicationDbContext (EF Core)
   └─ IStringLocalizer<SharedResource>
```

---

## 📈 Request/Response Cycle

```
1. HTTP Request Arrives
   ↓
2. ASP.NET Core Middleware Pipeline
   ├─ Authentication Middleware (checks Identity cookie)
   ├─ Authorization Middleware (checks [Authorize] attributes)
   └─ Routing Middleware (matches /Admin route)
   ↓
3. AdminController Action Invoked
   ├─ Dependencies injected by DI container
   ├─ ViewModels created from DTOs
   └─ View rendered with localized strings
   ↓
4. Service Layer Processes Business Logic
   ├─ AdminService methods called
   ├─ RoleAuthorizationService methods called
   ├─ UserManager/RoleManager methods called
   └─ IdentityResult returned to controller
   ↓
5. Data Access Layer Queries Database
   ├─ Entity Framework Core builds SQL queries
   ├─ DbContext tracks changes
   ├─ SQL queries executed on database server
   └─ Results mapped to entity objects
   ↓
6. Response Generated
   ├─ Success/Error status determined
   ├─ ViewModel populated with data
   ├─ View rendered with HTML
   └─ Localization strings injected
   ↓
7. HTTP Response Sent
   ├─ Status code (200, 302, 400, 403, 404, 500)
   ├─ Headers (Location for redirects)
   └─ Body (HTML or JSON)
   ↓
8. Browser Receives Response
   ├─ Displays rendered HTML
   ├─ Executes JavaScript if any
   └─ User sees updated page
```

---

## 🔑 Key Design Principles Applied

| Principle | Implementation |
|-----------|-----------------|
| **Separation of Concerns** | Layered architecture (Presentation → Business → Data → DB) |
| **Dependency Injection** | Constructor injection of services and repositories |
| **Repository Pattern** | Data access abstraction via IUserRepository, ISchoolClassRepository |
| **Service Pattern** | Business logic encapsulated in IAdminService, IRoleAuthorizationService |
| **DTO Pattern** | Data transfer via typed DTOs (UserDto, RoleDto, etc.) |
| **ViewModel Pattern** | Presentation data via typed ViewModels |
| **Authorization** | Role-based access control via [Authorize(Roles = "Admin")] |
| **Validation** | ModelState validation on controllers + service-level checks |
| **Error Handling** | IdentityResult status + user-friendly error messages |
| **Localization** | IStringLocalizer for English/Arabic support |
| **Security** | Composite primary keys prevent duplicates, FK constraints maintain integrity |
| **Async/Await** | All database operations use async/await pattern |

---

## 📊 Scaling Considerations

**Current Architecture Supports:**
- ✅ Hundreds of users
- ✅ Tens of thousands of role assignments
- ✅ Composite key indexing on AspNetUserRoles (highly optimized)
- ✅ Foreign key indexing on TeacherClass (highly optimized)
- ✅ Asynchronous database operations (non-blocking)

**For Higher Scale (Future):**
- 📈 Add caching layer (Redis) for frequently queried roles
- 📈 Implement pagination for large user lists
- 📈 Add database query optimization / query indexes
- 📈 Implement role hierarchies for complex authorization
- 📈 Add audit logging table for tracking changes
- 📈 Implement API rate limiting

---

**Architecture Document Status:** ✅ Complete  
**Last Updated:** 2025  
**Framework:** ASP.NET Core + Entity Framework Core
