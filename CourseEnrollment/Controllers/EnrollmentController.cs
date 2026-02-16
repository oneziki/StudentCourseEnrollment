using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseEnrollment.Shared.Models;

namespace CourseEnrollment.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentController : ControllerBase
{
    private readonly AppDbContext _context;

    public EnrollmentController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] string username)
    {
        if (string.IsNullOrEmpty(username)) return BadRequest("Username is required");

        var student = await _context.Students.FirstOrDefaultAsync(s => s.Username == username);

        if (student == null)
        {
            student = new Student { Username = username, Name = username };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        return Ok(student);
    }

    [HttpGet("courses")]
    public async Task<List<Course>> GetCourses()
    {
        return await _context.Courses.ToListAsync();
    }

    [HttpGet("my-enrollments/{studentId}")]
    public async Task<List<EnrollmentRecord>> GetMyEnrollments(int studentId)
    {
        return await _context.Enrollments
            .Where(e => e.StudentId == studentId)
            .Include(e => e.Course)
            .ToListAsync();
    }

    [HttpPost("enroll")]
    public async Task<IActionResult> Enroll([FromBody] EnrollmentRecord record)
    {
        _context.Enrollments.Add(record);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("deregister/{id}")]
    public async Task<IActionResult> Deregister(int id)
    {
        var record = await _context.Enrollments.FindAsync(id);
        if (record == null) return NotFound();

        _context.Enrollments.Remove(record);
        await _context.SaveChangesAsync();
        return Ok();
    }
}