using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Domain.Entities;

public class ExchangeRateMarkup
{
    [Key]
    public long Id { get; set; }
    public required string BaseCurrency { get; set; }
    public required string TargetCurrency { get; set; }
    public required decimal RateMarkup { get; set; }
    public required string Alias { get; set; }
    public required DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public required string CreatedBy { get; set; }
}
