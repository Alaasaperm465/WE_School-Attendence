using DAL.Context;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public sealed class UserRepository(SchoolDbContext context) : IUserRepository
{
    public async Task<IReadOnlyList<ApplicationUser>> GetAllUsersAsync(CancellationToken cancellationToken = default) =>
        await context.Users.AsNoTracking()
            .OrderBy(user => user.DisplayName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ApplicationUser>> GetTeachersAsync(CancellationToken cancellationToken = default) =>
        await context.Users.AsNoTracking()
            .Include(user => user.Classes)
            .OrderBy(user => user.DisplayName)
            .ToListAsync(cancellationToken);

    public async Task<ApplicationUser?> GetByIdAsync(string userId, CancellationToken cancellationToken = default) =>
        await context.Users
            .Include(user => user.Classes)
            .FirstOrDefaultAsync(user => user.Id == userId, cancellationToken);

    public Task AddAsync(ApplicationUser user, CancellationToken cancellationToken = default) =>
        context.Users.AddAsync(user, cancellationToken).AsTask();

    public void Update(ApplicationUser user) => context.Users.Update(user);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
