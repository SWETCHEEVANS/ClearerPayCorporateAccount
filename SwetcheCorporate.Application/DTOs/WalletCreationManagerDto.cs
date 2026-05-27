namespace SwetcheCorporate.Application.DTOs
{
    public class WalletCreationManagerDto
    {
        public required string SwetcheID { get; set; }
        public required string RegNumber { get; set; }
        public required string CurrencyCode { get; set; }
        public required string WalletType { get; set; }
    }

    public class UpdateWalletCreationManagerDto
    {
        public required long Id { get; set; }
        public required string Reason { get; set; }
        public required string AdminUser { get; set; }
    }

     public class DeleteWalletCreationManagerDto
    {
        public required long Id { get; set; }
        public required string User { get; set; }
    }
}
