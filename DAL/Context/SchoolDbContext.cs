using DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context;

public sealed class SchoolDbContext(DbContextOptions<SchoolDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<SchoolClass> Classes => Set<SchoolClass>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<SchoolClass>()
            .HasOne(schoolClass => schoolClass.Teacher)
            .WithMany(teacher => teacher.Classes)
            .HasForeignKey(schoolClass => schoolClass.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Student>()
            .HasIndex(student => new { student.ClassId, student.StudentCode })
            .IsUnique();
        builder.Entity<Student>()
            .HasAlternateKey(student => new { student.ClassId, student.Id });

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
