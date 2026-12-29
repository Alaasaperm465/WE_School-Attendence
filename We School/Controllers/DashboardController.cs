using System.Security.Claims;
using BAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace We_School.Controllers;

[Authorize]
public sealed class DashboardController(IDashboardService dashboard) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var teacherId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var summary = await dashboard.GetForTeacherAsync(
            teacherId,
            DateOnly.FromDateTime(DateTime.Today),
            cancellationToken);
        return View(summary);
    }
}
