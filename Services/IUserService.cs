using PinionVoting.API.Models;

namespace PinionVoting.API.Services;

public interface IUserService
{
    Task<User> GetOrCreateUserAsync(string entraObjectId, string email, string? displayName, string? identityProvider);
    Task<User?> GetUserByEntraObjectIdAsync(string entraObjectId);
    Task<User?> GetUserByIdAsync(Guid userId);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<IEnumerable<string>> GetUserRolesAsync(Guid userId);
    Task<bool> AssignRoleAsync(Guid userId, string role, Guid assignedByUserId);
    Task<bool> RemoveRoleAsync(Guid userId, string role);
    Task<bool> IsAdminAsync(Guid userId);
    Task<bool> DeleteUserAsync(Guid userId);
}
