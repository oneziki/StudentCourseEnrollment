using CourseEnrollment.Shared.Models;

namespace CourseEnrollment.Shared.Services
{
    public class StudentService
    {
        private List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "John Doe", Username = "john", Password = "password", Email = "john@example.com" },
            new Student { Id = 2, Name = "Jane Smith", Username = "jane", Password = "password", Email = "jane@example.com" }
        };

        public (bool Success, string Message, Student? Student) Login(string username, string password)
        {
            var student = students.FirstOrDefault(s =>
                s.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                s.Password == password);

            if (student != null)
            {
                return (true, "Login successful", student);
            }

            return (false, "Invalid username or password", null);
        }

        public (bool Success, string Message, Student? Student) Register(string name, string username, string password, string email)
        {
            // Check if username already exists
            if (students.Any(s => s.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, "Username already exists", null);
            }

            // Check if email already exists
            if (students.Any(s => s.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, "Email already registered", null);
            }

            var newStudent = new Student
            {
                Id = students.Count + 1,
                Name = name,
                Username = username,
                Password = password,
                Email = email
            };

            students.Add(newStudent);
            return (true, "Registration successful", newStudent);
        }

        public Student? GetStudentById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        public List<Student> GetAllStudents()
        {
            return students.ToList();
        }

        public (bool Success, string Message, Student? Student) UpdateUser(
            int userId,
            string name,
            string username,
            string email,
            string currentPassword,
            string newPassword = "")
        {
            var student = students.FirstOrDefault(s => s.Id == userId);

            if (student == null)
            {
                return (false, "User not found", null);
            }

            // Check if username is taken by another user
            var existingUserWithUsername = students.FirstOrDefault(s =>
                s.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                s.Id != userId);

            if (existingUserWithUsername != null)
            {
                return (false, "Username is already taken", null);
            }

            // Check if email is taken by another user
            var existingUserWithEmail = students.FirstOrDefault(s =>
                s.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                s.Id != userId);

            if (existingUserWithEmail != null)
            {
                return (false, "Email is already registered", null);
            }

            // If trying to change password, verify current password
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (student.Password != currentPassword)
                {
                    return (false, "Current password is incorrect", null);
                }

                student.Password = newPassword;
            }

            // Update user details
            student.Name = name;
            student.Username = username;
            student.Email = email;

            return (true, "Profile updated successfully", student);
        }
    }
}