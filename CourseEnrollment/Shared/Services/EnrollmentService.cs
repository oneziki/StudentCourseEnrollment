using CourseEnrollment.Shared.Models;

namespace CourseEnrollment.Shared.Services;

public class EnrollmentService
{
    private List<EnrollmentRecord> _enrollments = new();
    private int _nextEnrollmentId = 1;
    private readonly StudentService _studentService;
    private readonly CourseService _courseService;

    public EnrollmentService(StudentService studentService, CourseService courseService)
    {
        _studentService = studentService;
        _courseService = courseService;
    }

    /// <summary>
    /// Get all enrollments for a specific student
    /// </summary>
    public List<EnrollmentRecord> GetStudentEnrollments(int studentId)
    {
        return _enrollments
            .Where(e => e.StudentId == studentId)
            .Select(e => new EnrollmentRecord
            {
                Id = e.Id,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrolledAt = e.EnrolledAt,
                Grade = e.Grade,
                Student = _studentService.GetStudentById(e.StudentId),
                Course = _courseService.GetCourseById(e.CourseId)
            })
            .ToList();
    }

    /// <summary>
    /// Get all students enrolled in a specific course
    /// </summary>
    public List<Student> GetStudentsInCourse(int courseId)
    {
        return _enrollments
            .Where(e => e.CourseId == courseId)
            .Select(e => _studentService.GetStudentById(e.StudentId))
            .Where(s => s != null)
            .Cast<Student>()
            .Distinct()
            .ToList();
    }

    /// <summary>
    /// Get enrollment count for a course
    /// </summary>
    public int GetCourseEnrollmentCount(int courseId)
    {
        return _enrollments.Count(e => e.CourseId == courseId);
    }

    /// <summary>
    /// Check if student is enrolled in a course
    /// </summary>
    public bool IsStudentEnrolled(int studentId, int courseId)
    {
        return _enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId);
    }

    /// <summary>
    /// Enroll a student in a course
    /// </summary>
    public (bool Success, string Message) Enroll(int studentId, int courseId)
    {
        // Verify student exists
        var student = _studentService.GetStudentById(studentId);
        if (student == null)
        {
            return (false, "Student not found.");
        }

        // Verify course exists
        var course = _courseService.GetCourseById(courseId);
        if (course == null)
        {
            return (false, "Course not found.");
        }

        // Check if already enrolled
        if (IsStudentEnrolled(studentId, courseId))
        {
            return (false, "You are already enrolled in this course.");
        }

        // Create enrollment
        var enrollment = new EnrollmentRecord
        {
            Id = _nextEnrollmentId++,
            StudentId = studentId,
            CourseId = courseId,
            EnrolledAt = DateTime.Now,
            Grade = "In Progress",
            Student = student,
            Course = course
        };

        _enrollments.Add(enrollment);
        return (true, $"Successfully enrolled in {course.Title}!");
    }

    /// <summary>
    /// Deregister (drop) a student from a course
    /// </summary>
    public (bool Success, string Message) Deregister(int enrollmentId, int studentId)
    {
        var enrollment = _enrollments.FirstOrDefault(e => e.Id == enrollmentId);

        if (enrollment == null)
        {
            return (false, "Enrollment not found.");
        }

        // Security check: ensure student owns this enrollment
        if (enrollment.StudentId != studentId)
        {
            return (false, "Unauthorized: You cannot drop another student's enrollment.");
        }

        var courseName = _courseService.GetCourseById(enrollment.CourseId)?.Title ?? "the course";

        _enrollments.Remove(enrollment);
        return (true, $"Successfully dropped {courseName}.");
    }

    /// <summary>
    /// Get all enrollments (for debugging not really important)
    /// </summary>
    public List<EnrollmentRecord> GetAllEnrollments()
    {
        return _enrollments;
    }
}