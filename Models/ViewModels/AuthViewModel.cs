namespace Webgiasu.Models.ViewModels
{
    public class LoginViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }

    public class RegisterViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        
        // Education Level Fields
        public string? EducationLevel { get; set; }
        public string? Grade { get; set; }
        public string? Faculty { get; set; }
        public string? Major { get; set; }
    }

    // ViewModel để tạo tài khoản Mentor và MentorManager
    public class CreateUserViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        
        // Education Level Fields
        public string? EducationLevel { get; set; }
        public string? Grade { get; set; }
        public string? Faculty { get; set; }
        public string? Major { get; set; }
    }
}
