using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourCFOApp.Shared.Models;

public class WorkTask
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [MaxLength(255)]
    public string EmployeeId { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? TodoId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(255)]
    public string TaskGroup { get; set; } = "General";

    [MaxLength(255)]
    public string? SubGroup { get; set; }

    [MaxLength(255)]
    public string? SubSubGroup { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "pending"; // pending, in_progress, completed

    public int? EstimatedHours { get; set; }
    public int? ActualHours { get; set; }

    public DateTime? DueDate { get; set; }

    [Required]
    [MaxLength(50)]
    public string Priority { get; set; } = "medium"; // low, medium, high, urgent

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    // Navigation properties
    [ForeignKey("EmployeeId")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("TodoId")]
    public virtual Todo? Todo { get; set; }

    public virtual ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public virtual ICollection<HiddenTask> HiddenTasks { get; set; } = new List<HiddenTask>();
}