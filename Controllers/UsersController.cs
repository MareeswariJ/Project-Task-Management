using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagementApi.Models;
using ProjectTaskManagementApi.DTOs;

namespace ProjectTaskManagementApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        return await _userManager.Users.ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] RegisterModel model, [FromQuery] UserRole role)
    {
        var userExists = await _userManager.FindByNameAsync(model.Username);
        if (userExists != null) return BadRequest("User already exists");

        var user = new User
        {
            UserName = model.Username,
            Email = model.Email,
            FullName = model.FullName,
            Role = role
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

        // Ensure role exists and assign it
        if (!await _roleManager.RoleExistsAsync(role.ToString()))
        {
            await _roleManager.CreateAsync(new IdentityRole(role.ToString()));
        }

        await _userManager.AddToRoleAsync(user, role.ToString());

        return Ok("User created and role assigned");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await _userManager.DeleteAsync(user);
        return NoContent();
    }
}
