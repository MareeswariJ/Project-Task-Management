using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagementApi.Models;

public enum TaskPriority
{
    Low,
    Medium,
    High
}

public enum TaskItemStatus
{
    Todo,
    InProgress,
    Completed
}

public class TaskItem
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public TaskItemStatus Status { get; set; }
    public DateTime DueDate { get; set; }
    
    public int ProjectId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Project? Project { get; set; }
    
    public string? AssignedEmployeeId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public User? AssignedEmployee { get; set; }
    
    [System.Text.Json.Serialization.JsonIgnore]
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
