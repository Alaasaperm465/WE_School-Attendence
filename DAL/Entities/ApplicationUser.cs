using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DAL.Entities;

public sealed class ApplicationUser : IdentityUser
{
    [Required, StringLength(120)]
    public string DisplayName { get; set; } = string.Empty;

    public ICollection<SchoolClass> Classes { get; set; } = new List<SchoolClass>();

    /// <summary>
    /// User roles for authorization
    /// </summary>
    public ICollection<UserRole> Roles { get; set; } = new List<UserRole>();
}
