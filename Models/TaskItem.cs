using System.ComponentModel.DataAnnotations;

namespace TaskAPI.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public int? UserId { get; set; }

    public int? CategoryId { get; set; }

    public DateTime? CreatedDate { get; set; }
}
