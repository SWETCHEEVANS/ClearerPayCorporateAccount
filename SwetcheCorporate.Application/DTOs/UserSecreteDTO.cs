using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SwetcheCorporate.Application.DTOs
{
    public class UserSecreteDTO { }

    // REQUESTS
    public record CreateSecretRequest(string SwetcheId, string TransactionSecret);

    public record UpdateSecretRequest(string SwetcheId, string CurrentSecret, string NewSecret);

    public record VerifySecretRequest(string SwetcheId, string InputSecret);

    // RESPONSES
    public record SecretResponse
    {
        public string SwetcheID { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
    }
}
