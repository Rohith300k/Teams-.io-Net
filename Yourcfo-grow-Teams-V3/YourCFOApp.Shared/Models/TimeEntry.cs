using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourCFOApp.Shared.Models;

public class TimeEntry
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [MaxLength(255)]
    public string EmployeeId { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? TaskId { get; set; }

    [MaxLength(255)]
    public string? TodoId { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    [Range(0.1, 24.0)]
    public decimal Hours { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("EmployeeId")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("TaskId")]
    public virtual WorkTask? Task { get; set; }

    [ForeignKey("TodoId")]
    public virtual Todo? Todo { get; set; }
}