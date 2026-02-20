using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagementApi.Data;
using ProjectTaskManagementApi.Models;
using System.Security.Claims;

namespace ProjectTaskManagementApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CommentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("task/{taskItemId}")]
    public async Task<ActionResult<IEnumerable<Comment>>> GetComments(int taskItemId)
    {
        return await _context.Comments
            .Where(c => c.TaskItemId == taskItemId)
            .Include(c => c.User)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Comment>> PostComment(Comment comment)
    {
        comment.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        comment.CreatedAt = DateTime.UtcNow;

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetComments", new { taskItemId = comment.TaskItemId }, comment);
    }
}
