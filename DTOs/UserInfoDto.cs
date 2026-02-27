namespace PinionVoting.API.DTOs;

public class UserInfoDto
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public List<string> Roles { get; set; } = new();
    public bool IsAdmin { get; set; }
}
