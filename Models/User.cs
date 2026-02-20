using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ProjectTaskManagementApi.Models;

public enum UserRole
{
    Admin,
    Manager,
    Employee
}

public class User : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
