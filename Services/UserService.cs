using Microsoft.EntityFrameworkCore;
using PinionVoting.API.Data;
using PinionVoting.API.Models;

namespace PinionVoting.API.Services;

public class UserService : IUserService
{
    private readonly VotingDbContext _context;
    private readonly ILogger<UserService> _logger;

    public UserService(VotingDbContext context, ILogger<UserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<User> GetOrCreateUserAsync(string entraObjectId, string email, string? displayName, string? identityProvider)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.EntraObjectId == entraObjectId);

        if (user != null)
        {
            _logger.LogInformation("Existing user found: {Email}", email);
            return user;
        }

        var isFirstUser = !await _context.Users.AnyAsync();
        
        user = new User
        {
            UserId = Guid.NewGuid(),
            EntraObjectId = entraObjectId,
            Email = email,
            DisplayName = displayName,
            IdentityProvider = identityProvider,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);

        var defaultRole = isFirstUser ? "Admin" : "Citizen";
        var userRole = new UserRole
        {
            UserId = user.UserId,
            Role = defaultRole,
            AssignedAt = DateTime.UtcNow
        };
        
        _context.UserRoles.Add(userRole);
        user.UserRoles.Add(userRole);

        await _context.SaveChangesAsync();

        _logger.LogInformation("New user created: {Email} with role: {Role}", email, defaultRole);
        
        return user;
    }

    public async Task<User?> GetUserByEntraObjectIdAsync(string entraObjectId)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.EntraObjectId == entraObjectId);
    }

    public async Task<IEnumerable<string>> GetUserRolesAsync(Guid userId)
    {
        return await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.Role)
            .ToListAsync();
    }

    public async Task<bool> AssignRoleAsync(Guid userId, string role, Guid assignedByUserId)
    {
        var validRoles = new[] { "Citizen", "GovernmentWorker", "NGO", "Press", "Investor", "Other", "Admin" };
        if (!validRoles.Contains(role))
        {
            _logger.LogWarning("Invalid role: {Role}", role);
            return false;
        }

        var existingRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.Role == role);

        if (existingRole != null)
        {
            _logger.LogInformation("User {UserId} already has role {Role}", userId, role);
            return true;
        }

        var userRole = new UserRole
        {
            UserId = userId,
            Role = role,
            AssignedAt = DateTime.UtcNow
        };

        _context.UserRoles.Add(userRole);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Role {Role} assigned to user {UserId} by {AssignedBy}", role, userId, assignedByUserId);
        return true;
    }

    public async Task<bool> IsAdminAsync(Guid userId)
    {
        return await _context.UserRoles
            .AnyAsync(ur => ur.UserId == userId && ur.Role == "Admin");
    }

    public async Task<User?> GetUserByIdAsync(Guid userId)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> RemoveRoleAsync(Guid userId, string role)
    {
        var userRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.Role == role);

        if (userRole == null)
        {
            _logger.LogWarning("Role {Role} not found for user {UserId}", role, userId);
            return false;
        }

        _context.UserRoles.Remove(userRole);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Role {Role} removed from user {UserId}", role, userId);
        return true;
    }

    public async Task<bool> DeleteUserAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null)
        {
            _logger.LogWarning("User {UserId} not found for deletion", userId);
            return false;
        }

        // Remove all user roles first
        _context.UserRoles.RemoveRange(user.UserRoles);

        // Remove user
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User {UserId} ({Email}) deleted", userId, user.Email);
        return true;
    }
}
