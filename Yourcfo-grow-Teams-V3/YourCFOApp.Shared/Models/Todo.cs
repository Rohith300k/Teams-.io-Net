using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourCFOApp.Shared.Models;

public class Todo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Group { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Subgroup { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(255)]
    public string? EmployeeId { get; set; }

    public int? EstimatedHours { get; set; }

    public bool Active { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("EmployeeId")]
    public virtual Employee? Employee { get; set; }
    
    public virtual ICollection<WorkTask> Tasks { get; set; } = new List<WorkTask>();
    public virtual ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public virtual ICollection<HiddenTodo> HiddenTodos { get; set; } = new List<HiddenTodo>();
}