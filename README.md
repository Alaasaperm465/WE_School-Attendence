# We School

We School is an ASP.NET Core MVC attendance manager for teachers. It is organized into three layers:

- **We School** contains MVC controllers, view models, views, authentication screens, and the responsive dashboard.
- **BAL** contains the DTOs and business services for classes, students, attendance, dashboard summaries, and Excel import/export.
- **DAL** contains the EF Core context, Identity user and school entities, repository contracts/implementations, and migrations.

The runtime dependency direction is **MVC controller -> BAL service -> DAL repository -> SQL Server**. `AddBusinessAccess` wires the BAL services and delegates persistence registration to `AddDataAccess`.

## Run locally

1. Install the .NET 10 SDK and SQL Server LocalDB, or change `ConnectionStrings:DefaultConnection` in `We School\appsettings.json` to your SQL Server connection string. Do not commit credentials.
2. Install the EF command-line tool if needed: `dotnet tool install --global dotnet-ef --version 10.0.16`.
3. From the solution directory, create/update the database: `dotnet ef database update --project "DAL\DAL.csproj" --startup-project "We School\We School.csproj"`.
4. Run the MVC project: `dotnet run --project "We School\We School.csproj"`.
5. Register a teacher account. The application stores each class with that teacher's Identity ID and scopes class, student, attendance, report, and spreadsheet operations to the signed-in teacher.

The initial migration creates ASP.NET Core Identity tables and the class, student, and attendance tables. It includes a unique student code within each class and a unique attendance row per student and date. Class/student deletions are intentionally restricted when they would orphan dependent records or erase attendance history.

## Excel

The student template uses these headings in order: `Full Name`, `Student Code`, `Phone Number`, `Parent Phone Number`. Uploads are limited to `.xlsx` files up to 10 MB. Valid rows are imported; invalid or duplicate rows are reported without being inserted. Student and attendance exports are available from the relevant class/report screens.
