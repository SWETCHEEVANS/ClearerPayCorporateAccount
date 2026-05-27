namespace SwetcheCorporate.Application.DTOs;

public class WalletAccountRegistrationDto
{
    public string SwetcheID { get; set; }
    public string AccountNumber { get; set; } // The NUBAN from Kredi
    public string AccountName { get; set; }
    public string BankName { get; set; } = "Kredi Bank";
    public string Provider { get; set; } = "Kredi";
}