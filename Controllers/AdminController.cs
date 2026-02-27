using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    [HttpPost("assign-role")]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest request)
    {
        var oid = User.FindFirstValue("oid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(oid))
            return Unauthorized(new { error = "Invalid token" });

        var adminUser = await _userService.GetUserByEntraObjectIdAsync(oid);
        
        if (adminUser == null)
            return Unauthorized(new { error = "User not found" });

        var isAdmin = await _userService.IsAdminAsync(adminUser.UserId);
        
        if (!isAdmin)
            return Forbid();

        var success = await _userService.AssignRoleAsync(request.UserId, request.Role, adminUser.UserId);
        
        if (!success)
            return BadRequest(new { error = "Failed to assign role" });

        return Ok(new { message = "Role assigned successfully" });
    }
}

public class AssignRoleRequest
{
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}
