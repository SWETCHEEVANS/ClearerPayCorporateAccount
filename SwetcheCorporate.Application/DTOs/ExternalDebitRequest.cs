namespace SwetcheCorporate.Application.DTOs;

public class ExternalDebitRequest
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Narration { get; set; } = string.Empty;

    /// <summary>
    /// This should be the Kredi Transaction Reference (transactionRef)
    /// to link the banking movement to the wallet movement.
    /// </summary>
    public string ExternalReference { get; set; } = string.Empty;

    public string Currency { get; set; } = "NGN";

    // Optional: Add a 'Category' if your wallet system tracks
    // different types of debits (e.g., Transfer, BillPay, Fees)
    public string TransactionCategory { get; set; } = "Transfer";
}
