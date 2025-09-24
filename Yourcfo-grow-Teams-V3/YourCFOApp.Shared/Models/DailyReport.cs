using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourCFOApp.Shared.Models;

public class DailyReport
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [MaxLength(255)]
    public string EmployeeId { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int TotalHours { get; set; }

    [Required]
    public int TasksCompleted { get; set; }

    [MaxLength(2000)]
    public string? AdditionalActivities { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("EmployeeId")]
    public virtual Employee Employee { get; set; } = null!;
}