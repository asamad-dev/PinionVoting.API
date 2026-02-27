using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using PinionVoting.API.DTOs;
using PinionVoting.API.Services;
using System.Security.Claims;

namespace PinionVoting.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserService userService, ILogger<AuthController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserInfoDto>> GetCurrentUser()
    {
        var oid = User.FindFirstValue("oid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue("preferred_username") 
                    ?? User.FindFirstValue(ClaimTypes.Email)
                    ?? User.FindFirstValue("email")
                    ?? User.FindFirstValue("upn");
        var displayName = User.FindFirstValue("name") ?? User.FindFirstValue(ClaimTypes.Name);

        if (string.IsNullOrEmpty(oid))
        {
            _logger.LogWarning("Missing oid claim from JWT. Available claims: {Claims}", 
                string.Join(", ", User.Claims.Select(c => c.Type)));
            return Unauthorized(new { error = "Invalid token: missing user identifier" });
        }

        // If no email found, use oid as email (fallback for testing)
        if (string.IsNullOrEmpty(email))
        {
            email = $"{oid}@external-id.local";
            _logger.LogInformation("No email claim found, using fallback: {Email}", email);
        }

        var identityProvider = User.FindFirstValue("idp") ?? "ExternalID";
        var user = await _userService.GetOrCreateUserAsync(oid, email, displayName ?? "User", identityProvider);

        var roles = await _userService.GetUserRolesAsync(user.UserId);
        var isAdmin = await _userService.IsAdminAsync(user.UserId);

        return Ok(new UserInfoDto
        {
            UserId = user.UserId,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Roles = roles.ToList(),
            IsAdmin = isAdmin
        });
    }
}
