using DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context;

public sealed class SchoolDbContext(DbContextOptions<SchoolDbContext> options)
    : IdentityDbContext<ApplicationUser, Role, string, IdentityUserClaim<string>, UserRole, IdentityUserLogin<string>, IdentityRoleClaim<string>, IdentityUserToken<string>>(options)
{
    public DbSet<SchoolClass> Classes => Set<SchoolClass>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure UserRole relationship
        builder.Entity<UserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });

        builder.Entity<UserRole>()
            .HasOne(ur => ur.User)
            .WithMany(user => user.Roles)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(role => role.UserRoles)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure SchoolClass relationship
        builder.Entity<SchoolClass>()
            .HasOne(schoolClass => schoolClass.Teacher)
            .WithMany(teacher => teacher.Classes)
            .HasForeignKey(schoolClass => schoolClass.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure Student
        builder.Entity<Student>()
            .HasIndex(student => new { student.ClassId, student.StudentCode })
            .IsUnique();
        builder.Entity<Student>()
            .HasAlternateKey(student => new { student.ClassId, student.Id });

        // Configure Attendance
        builder.Entity<Attendance>()
            .HasIndex(attendance => new { attendance.StudentId, attendance.AttendanceDate })
            .IsUnique();
        builder.Entity<Attendance>()
            .HasOne(attendance => attendance.Student)
            .WithMany(student => student.Attendances)
            .HasForeignKey(attendance => new { attendance.ClassId, attendance.StudentId })
            .HasPrincipalKey(student => new { student.ClassId, student.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Attendance>()
            .HasOne(attendance => attendance.Class)
            .WithMany()
            .HasForeignKey(attendance => attendance.ClassId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

