using System.ComponentModel.DataAnnotations;
using ProjectTaskManagementApi.Models;

namespace ProjectTaskManagementApi.DTOs;

public class ProjectDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class TaskItemDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public TaskItemStatus Status { get; set; }
    public DateTime DueDate { get; set; }
    public int ProjectId { get; set; }
    public string? AssignedEmployeeId { get; set; }
}
