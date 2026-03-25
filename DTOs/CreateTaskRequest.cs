using System.ComponentModel.DataAnnotations;

namespace TaskAPI.DTOs;

public class CreateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public int? UserId { get; set; }

    public int? CategoryId { get; set; }
}
