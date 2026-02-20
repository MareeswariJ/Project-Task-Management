using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagementApi.Models;

public class Comment
{
    public int Id { get; set; }
    
    [Required]
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public int TaskItemId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public TaskItem? TaskItem { get; set; }
    
    public string UserId { get; set; } = string.Empty;
    [System.Text.Json.Serialization.JsonIgnore]
    public User? User { get; set; }
}
