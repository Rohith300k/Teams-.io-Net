namespace YourCFOApp.Shared.DTOs;

public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class EmployeeLoginDto
{
    public string PhoneNumber { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public UserDto? User { get; set; }
    public EmployeeDto? Employee { get; set; }
    public string? RedirectUrl { get; set; }
}

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "user";
    public string? TeamId { get; set; }
    public bool IsActive { get; set; }
    public string? ProfilePhoto { get; set; }
    public string? Designation { get; set; }
    public bool OnboardingCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}