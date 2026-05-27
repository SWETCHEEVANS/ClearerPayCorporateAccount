namespace SwetcheCorporate.Application.DTOs
{
    public class ExchangeRateResult
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public decimal ExchangeRate { get; set; }

        public static ExchangeRateResult Success(string? pair, string? txntype, decimal rate)
        {
            return new ExchangeRateResult
            {
                Status = true,
                Message = $"{pair} {txntype} Rate retrieved successfully",
                ExchangeRate = rate,
            };
        }

        public static ExchangeRateResult Failure(string message)
        {
            return new ExchangeRateResult
            {
                Status = false,
                Message = message,
                ExchangeRate = 0,
            };
        }
    }
}
