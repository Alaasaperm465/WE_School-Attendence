using Microsoft.AspNetCore.Identity;

namespace DAL.Entities;

/// <summary>
/// Represents the relationship between a user and a role for authorization
/// </summary>
public sealed class UserRole : IdentityUserRole<string>
{
    public ApplicationUser User { get; set; } = null!;
    public Role Role { get; set; } = null!;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
}
