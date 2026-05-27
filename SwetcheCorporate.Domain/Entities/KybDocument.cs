using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Domain.Entities;

public class KybDocument
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(10)]
    public required string SwetcheID { get; set; }

    [Required]
    [StringLength(10)]
    public required string RegistrationNumber { get; set; }

    [Required]
    public required string DocumentType { get; set; }

    public required string FileName { get; set; }

    [Required]
    public required string StoragePath { get; set; } // The path on disk/blob

    public string Status { get; set; } = "PENDING_REVIEW";

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
