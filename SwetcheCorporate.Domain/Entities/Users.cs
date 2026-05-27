namespace SwetcheCorporate.Domain.Entities;

public class Users
{
    public Guid Id { get; set; }
    public required string SwetcheID { get; set; } = string.Empty;
    public required string FirstName { get; set; } = string.Empty;
    public required string Othernames { get; set; } = string.Empty;
    public required string LastName { get; set; } = string.Empty;
    public required string Email { get; set; } = string.Empty;
    public required string PhoneNumber { get; set; } = string.Empty;
    public required string Gender { get; set; } = string.Empty;
    public string BVN { get; set; } = string.Empty;
    public string NIN { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
}
