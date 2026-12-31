using DAL.Entities;

namespace DAL.Interfaces;

public interface IUserRepository
{
    Task<IReadOnlyList<ApplicationUser>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationUser>> GetTeachersAsync(CancellationToken cancellationToken = default);
    Task<ApplicationUser?> GetByIdAsync(string userId, CancellationToken cancellationToken = default);
    Task AddAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    void Update(ApplicationUser user);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
