namespace CourseEnrollment.Shared.Models;

public class UserSession
{
    public Student? CurrentUser { get; set; }
    public bool IsLoggedIn => CurrentUser != null;
}