using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PinionVoting.API.DTOs;
using PinionVoting.API.Services;
using System.Security.Claims;

namespace PinionVoting.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IUserService userService, ILogger<AdminController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    private async Task<Guid?> GetCurrentUserIdAsync()
    {
        var oid = User.FindFirstValue("oid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(oid))
            return null;

        var user = await _userService.GetUserByEntraObjectIdAsync(oid);
        return user?.UserId;
    }

    private async Task<bool> IsCurrentUserAdminAsync()
    {
        var userId = await GetCurrentUserIdAsync();
        if (userId == null)
            return false;

        return await _userService.IsAdminAsync(userId.Value);
    }

    /// <summary>
    /// Get all users (Admin only)
    /// </summary>
    [HttpGet("users")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
    {
        if (!await IsCurrentUserAdminAsync())
            return Forbid();

        var users = await _userService.GetAllUsersAsync();
        
        var userDtos = users.Select(u => new UserDto
        {
            UserId = u.UserId,
            Email = u.Email,
            DisplayName = u.DisplayName,
            Roles = u.UserRoles.Select(ur => ur.Role).ToList(),
            CreatedAt = u.CreatedAt,
            IsActive = u.IsActive
        });

        return Ok(userDtos);
    }

    /// <summary>
    /// Assign role to user (Admin only)
    /// </summary>
    [HttpPost("users/{userId}/roles")]
    public async Task<IActionResult> AssignRole(Guid userId, [FromBody] AssignRoleRequest request)
    {
        var adminUserId = await GetCurrentUserIdAsync();
        if (adminUserId == null)
            return Unauthorized(new { error = "Invalid token" });

        if (!await IsCurrentUserAdminAsync())
            return Forbid();

        // Prevent admin from changing their own roles
        if (userId == adminUserId.Value)
            return BadRequest(new { error = "Cannot modify your own roles" });

        var success = await _userService.AssignRoleAsync(userId, request.Role, adminUserId.Value);
        
        if (!success)
            return BadRequest(new { error = "Failed to assign role" });

        return Ok(new { message = $"Role '{request.Role}' assigned successfully" });
    }

    /// <summary>
    /// Remove role from user (Admin only)
    /// </summary>
    [HttpDelete("users/{userId}/roles/{role}")]
    public async Task<IActionResult> RemoveRole(Guid userId, string role)
    {
        var adminUserId = await GetCurrentUserIdAsync();
        if (adminUserId == null)
            return Unauthorized(new { error = "Invalid token" });

        if (!await IsCurrentUserAdminAsync())
            return Forbid();

        // Prevent admin from removing their own Admin role
        if (userId == adminUserId.Value && role == "Admin")
            return BadRequest(new { error = "Cannot remove your own Admin role" });

        var success = await _userService.RemoveRoleAsync(userId, role);
        
        if (!success)
            return NotFound(new { error = "Role not found for user" });

        return Ok(new { message = $"Role '{role}' removed successfully" });
    }

    /// <summary>
    /// Delete user (Admin only)
    /// </summary>
    [HttpDelete("users/{userId}")]
    public async Task<IActionResult> DeleteUser(Guid userId)
    {
        var adminUserId = await GetCurrentUserIdAsync();
        if (adminUserId == null)
            return Unauthorized(new { error = "Invalid token" });

        if (!await IsCurrentUserAdminAsync())
            return Forbid();

        // Prevent admin from deleting themselves
        if (userId == adminUserId.Value)
            return BadRequest(new { error = "Cannot delete your own account" });

        var success = await _userService.DeleteUserAsync(userId);
        
        if (!success)
            return NotFound(new { error = "User not found" });

        return Ok(new { message = "User deleted successfully" });
    }
}

public class AssignRoleRequest
{
    public string Role { get; set; } = string.Empty;
}
