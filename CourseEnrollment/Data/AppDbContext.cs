using Microsoft.EntityFrameworkCore;
using CourseEnrollment.Shared.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<EnrollmentRecord> Enrollments => Set<EnrollmentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Just seeding some courses
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "C# Fundamentals", Description = "Learn the basics of C#." },
            new Course { Id = 2, Title = "Blazor WebAssembly", Description = "Build modern web apps." },
            new Course { Id = 3, Title = "Entity Framework Core", Description = "Master database access." }
        );
    }
}