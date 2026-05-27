using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Domain.Entities;

public class Client
{
    [Key]
    public long Id { get; set; }

    [Required, MaxLength(100)]
    public string AppName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string AppId { get; set; } = string.Empty;

    [Required]
    public string AppKeyHash { get; set; } = string.Empty;

    [Required]
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastUsedAt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
}
