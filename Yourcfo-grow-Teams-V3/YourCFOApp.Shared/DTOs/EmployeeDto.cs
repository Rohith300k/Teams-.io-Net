namespace YourCFOApp.Shared.DTOs;

public class EmployeeDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? TelegramChatId { get; set; }
    public string? TelegramUsername { get; set; }
    public string? ProfilePhoto { get; set; }
    public string? MobileNumber { get; set; }
    public string? OutlookEmail { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? Designation { get; set; }
    public string? ManagerId { get; set; }
    public bool OnboardingCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateEmployeeDto
{
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? TelegramChatId { get; set; }
    public string? TelegramUsername { get; set; }
    public string? ProfilePhoto { get; set; }
    public string? MobileNumber { get; set; }
    public string? OutlookEmail { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? Designation { get; set; }
    public string? ManagerId { get; set; }
    public bool OnboardingCompleted { get; set; } = false;
}

public class UpdateEmployeeDto
{
    public string? Name { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Department { get; set; }
    public bool? IsActive { get; set; }
    public string? TelegramChatId { get; set; }
    public string? TelegramUsername { get; set; }
    public string? ProfilePhoto { get; set; }
    public string? MobileNumber { get; set; }
    public string? OutlookEmail { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? Designation { get; set; }
    public string? ManagerId { get; set; }
    public bool? OnboardingCompleted { get; set; }
}