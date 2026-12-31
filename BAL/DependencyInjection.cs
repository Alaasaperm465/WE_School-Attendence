using BAL.Interfaces;
using BAL.Services;
using DAL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BAL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataAccess(configuration);
        services.AddScoped<ISchoolClassService, SchoolClassService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IStudentSpreadsheetService, StudentSpreadsheetService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IRoleAuthorizationService, RoleAuthorizationService>();
        return services;
    }
}
