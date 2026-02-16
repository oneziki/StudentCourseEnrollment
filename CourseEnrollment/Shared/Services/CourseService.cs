using CourseEnrollment.Shared.Models;

namespace CourseEnrollment.Shared.Services;

public class CourseService
{
    private List<Course> _courses = new();

    public CourseService()
    {
        // Just seeding initial courses
        _courses.Add(new Course { Id = 1, Title = "C# Fundamentals", Description = "Learn the basics of C#.", Credits = 3 });
        _courses.Add(new Course { Id = 2, Title = "Blazor WebAssembly", Description = "Build modern web apps.", Credits = 4 });
        _courses.Add(new Course { Id = 3, Title = "Entity Framework Core", Description = "Master database access.", Credits = 3 });
        _courses.Add(new Course { Id = 4, Title = "ASP.NET Core API", Description = "Build RESTful APIs.", Credits = 4 });
        _courses.Add(new Course { Id = 5, Title = "Web Design", Description = "Front-end design principles.", Credits = 3 });
    }

    /// <summary>
    /// Get all courses
    /// </summary>
    public List<Course> GetAllCourses()
    {
        return _courses;
    }

    /// <summary>
    /// Get course by ID
    /// </summary>
    public Course? GetCourseById(int courseId)
    {
        return _courses.FirstOrDefault(c => c.Id == courseId);
    }

    /// <summary>
    /// Add a new course
    /// </summary>
    public Course AddCourse(string title, string description, int credits)
    {
        var newId = _courses.Any() ? _courses.Max(c => c.Id) + 1 : 1;
        var course = new Course
        {
            Id = newId,
            Title = title,
            Description = description,
            Credits = credits
        };
        _courses.Add(course);
        return course;
    }
}