namespace SwetcheCorporate.Domain.Entities;

public class PayoutMgr
{
    public long Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public string PayoutType { get; set; } = string.Empty;
    public string TransactionStatus { get; set; } = "Pending Approval";
    public DateTime? UpdatedAt { get; set; } // Will store timestamp as string per req
    public DateTime RequestAt { get; set; } = DateTime.UtcNow; // ISO 8601
    public string? UpdatedBy { get; set; }
    public string? RequestedBy { get; set; }
    public string? Remark { get; set; } = string.Empty;
}
