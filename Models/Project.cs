using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagementApi.Models;

public class Project
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    [System.Text.Json.Serialization.JsonIgnore]
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
