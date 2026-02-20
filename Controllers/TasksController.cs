using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagementApi.Data;
using ProjectTaskManagementApi.Models;
using ProjectTaskManagementApi.DTOs;
using System.Security.Claims;

namespace ProjectTaskManagementApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks(
        [FromQuery] TaskItemStatus? status,
        [FromQuery] TaskPriority? priority,
        [FromQuery] string? assignedUser,
        [FromQuery] int? projectId)
    {
        var query = _context.Tasks.AsQueryable();

        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (priority.HasValue) query = query.Where(t => t.Priority == priority.Value);
        if (!string.IsNullOrEmpty(assignedUser)) query = query.Where(t => t.AssignedEmployeeId == assignedUser);
        if (projectId.HasValue) query = query.Where(t => t.ProjectId == projectId.Value);

        return await query.Include(t => t.AssignedEmployee).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItem>> GetTask(int id)
    {
        var task = await _context.Tasks
            .Include(t => t.AssignedEmployee)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null) return NotFound();

        return task;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<TaskItem>> PostTask(TaskItemDto taskDto)
    {
        // 1. Validate Project exists
        var projectExists = await _context.Projects.AnyAsync(p => p.Id == taskDto.ProjectId);
        if (!projectExists)
        {
            return BadRequest($"Project with ID {taskDto.ProjectId} does not exist. Please check GET /api/Projects.");
        }

        // 2. Validate Assigned Employee exists (if provided)
        if (!string.IsNullOrEmpty(taskDto.AssignedEmployeeId))
        {
            var employeeExists = await _context.Users.AnyAsync(u => u.Id == taskDto.AssignedEmployeeId);
            if (!employeeExists)
            {
                return BadRequest($"User with ID {taskDto.AssignedEmployeeId} does not exist. Please check GET /api/Users.");
            }
        }

        var task = new TaskItem
        {
            Title = taskDto.Title,
            Description = taskDto.Description,
            Priority = taskDto.Priority,
            Status = taskDto.Status,
            DueDate = taskDto.DueDate,
            ProjectId = taskDto.ProjectId,
            AssignedEmployeeId = taskDto.AssignedEmployeeId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetTask", new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutTask(int id, TaskItem task)
    {
        if (id != task.Id) return BadRequest();

        // Employees can only update status and description of their own tasks
        if (User.IsInRole("Employee"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existingTask = await _context.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
            if (existingTask == null || existingTask.AssignedEmployeeId != userId)
                return Forbid();
            
            // Allow update but maybe limit fields in a real app (DTOs)
        }

        _context.Entry(task).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TaskExists(id)) return NotFound();
            else throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TaskExists(int id)
    {
        return _context.Tasks.Any(e => e.Id == id);
    }
}
