using BAL.DTOs;

namespace BAL.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetForTeacherAsync(string teacherId, DateOnly date, CancellationToken cancellationToken = default);
}
