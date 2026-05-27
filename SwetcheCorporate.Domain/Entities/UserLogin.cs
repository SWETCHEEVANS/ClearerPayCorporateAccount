namespace SwetcheCorporate.Domain.Entities;

public class UserLogin
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; } = false;
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; } = DateTime.UtcNow;
}
