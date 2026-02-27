namespace PinionVoting.API.Models;

public class UserRole
{
    public int UserRoleId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }

    public User User { get; set; } = null!;
}
