using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourCFOApp.Shared.Models;

public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Department { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Messaging fields
    [MaxLength(255)]
    public string? TelegramChatId { get; set; }

    [MaxLength(255)]
    public string? TelegramUsername { get; set; }

    // Profile fields
    [MaxLength(500)]
    public string? ProfilePhoto { get; set; }

    [MaxLength(50)]
    public string? MobileNumber { get; set; }

    [MaxLength(255)]
    public string? OutlookEmail { get; set; }

    [MaxLength(50)]
    public string? WhatsappNumber { get; set; }

    [MaxLength(255)]
    public string? Designation { get; set; }

    [MaxLength(255)]
    public string? ManagerId { get; set; }

    public bool OnboardingCompleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("ManagerId")]
    public virtual Employee? Manager { get; set; }
    
    public virtual ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
    public virtual ICollection<WorkTask> Tasks { get; set; } = new List<WorkTask>();
    public virtual ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public virtual ICollection<DailyReport> DailyReports { get; set; } = new List<DailyReport>();
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public virtual ICollection<HiddenTodo> HiddenTodos { get; set; } = new List<HiddenTodo>();
    public virtual ICollection<HiddenTask> HiddenTasks { get; set; } = new List<HiddenTask>();
}