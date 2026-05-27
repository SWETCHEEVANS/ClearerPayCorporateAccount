using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Infrastructure.Integrations.Korapay;

public class KorapayService : IKorapayService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<KorapayService> _logger;
    private readonly IConfiguration _configuration;

    public KorapayService(
        HttpClient httpClient,
        ILogger<KorapayService> logger,
        IConfiguration configuration
    )
    {
        _httpClient = httpClient;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<KoraResponse<List<KoraBank>>> GetBanksAsync(string countryCode = "NG")
    {
        var response = await _httpClient.GetAsync(
            $"merchant/api/v1/misc/banks?countryCode={countryCode}"
        );
        return await HandleResponse<List<KoraBank>>(response, "GetBanks");
    }

    public async Task<KoraResponse<NameEnquiryData>> ResolveAccountAsync(KoraResolveRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "merchant/api/v1/misc/banks/resolve",
            request
        );
        return await HandleResponse<NameEnquiryData>(response, "ResolveAccount");
    }

    public async Task<KoraResponse<KoraTransaction>> InitiatePayoutAsync(
        KoraDisburseRequest request
    )
    {
        // Note: Disbursements are usually POST requests
        var response = await _httpClient.PostAsJsonAsync(
            "merchant/api/v1/transactions/disburse",
            request
        );
        return await HandleResponse<KoraTransaction>(response, "InitiatePayout");
    }

    public async Task<KoraResponse<KoraTransaction>> VerifyPayoutAsync(string transactionReference)
    {
        // Verification is a GET request
        var response = await _httpClient.GetAsync(
            $"merchant/api/v1/transactions/{transactionReference}"
        );
        return await HandleResponse<KoraTransaction>(response, "VerifyPayout");
    }

    public async Task<KoraResponse<object>> UpdateKycAsync(string reference, object kycData)
    {
        var response = await _httpClient.PatchAsJsonAsync(
            $"api/v1/virtual-bank-account/account-holders/{reference}/update-kyc",
            kycData
        );
        return await HandleResponse<object>(response, "UpdateKyc");
    }

    public async Task<KoraResponse<VirtualAccountDetails>> GetVirtualAccountAsync(
        string accountReference
    )
    {
        var response = await _httpClient.GetAsync(
            $"merchant/api/v1/virtual-bank-account/{accountReference}"
        );
        return await HandleResponse<VirtualAccountDetails>(response, "GetVirtualAccount");
    }

    // --- Transaction Sync ---

    public async Task<KoraResponse<List<object>>> GetTransactionsByAccountNumberAsync(
        string accountNumber
    )
    {
        var response = await _httpClient.GetAsync(
            $"merchant/api/v1/virtual-bank-account/transactions?account_number={accountNumber}"
        );
        return await HandleResponse<List<object>>(response, "GetTransactions");
    }

    public async Task<KoraResponse<AccountHolderDetails>> CreateAccountHolderAsync(
        AccountHolderRequest request
    )
    {
        // Note: Account Holder creation uses the base API, not /merchant
        var response = await _httpClient.PostAsJsonAsync(
            "api/v1/virtual-bank-account/account-holders",
            request
        );
        return await HandleResponse<AccountHolderDetails>(response, "CreateAccountHolder");
    }

    public async Task<KoraResponse<VirtualAccountDetails>> CreateVirtualAccountAsync(
        VirtualAccountRequestDto request
    )
    {
        // Note: Fixed Virtual Accounts use /merchant
        var response = await _httpClient.PostAsJsonAsync(
            "merchant/api/v1/virtual-bank-account",
            request
        );
        return await HandleResponse<VirtualAccountDetails>(response, "CreateVirtualAccount");
    }

    public async Task<KoraResponse<UploadUrlResponse>> GenerateUploadUrlAsync(
        FileUploadRequest request
    )
    {
        var payload = new
        {
            reference = $"REF_{Guid.NewGuid():N}",
            purpose = "kyc_document",
            content_type = request.ContentType,
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/v1/files/generate-upload-url",
            payload
        );
        return await HandleResponse<UploadUrlResponse>(response, "GenerateUploadUrl");
    }

    public async Task<KoraResponse<List<KoraTransaction>>> GetAccountTransactionsAsync(
        string accountNumber
    )
    {
        var response = await _httpClient.GetAsync(
            $"merchant/api/v1/virtual-bank-account/transactions?account_number={accountNumber}"
        );
        return await HandleResponse<List<KoraTransaction>>(response, "GetTransactions");
    }

    // --- Private Helper to handle 422s and Logging ---

    // Define this at the TOP of your KorapayService class
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        // This maps Korapay's "account_number" to your "AccountNumber"
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    private async Task<KoraResponse<T>> HandleResponse<T>(
        HttpResponseMessage response,
        string methodName
    )
    {
        var content = await response.Content.ReadAsStringAsync();

        // Log all non-success codes for debugging
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError(
                "Korapay {Method} Failed. Status: {Status}, Content: {Content}",
                methodName,
                response.StatusCode,
                content
            );
        }

        try
        {
            var result = JsonSerializer.Deserialize<KoraResponse<T>>(content, _jsonOptions);

            // Ensure we NEVER return a raw null to the caller
            return result
                ?? new KoraResponse<T>
                {
                    Status = false,
                    Message = $"Failed to parse Korapay response. Status: {response.StatusCode}",
                };
        }
        catch (JsonException ex)
        {
            _logger.LogCritical(
                ex,
                "Invalid JSON received from Korapay during {Method}",
                methodName
            );
            return new KoraResponse<T>
            {
                Status = false,
                Message = "Korapay returned an unreadable response.",
            };
        }
    }

    public async Task<KoraResponse<UploadUrlResponse>?> GenerateUploadUrlAsync(
        string fileName,
        string contentType
    )
    {
        var payload = new { file_name = fileName, content_type = contentType };

        var response = await _httpClient.PostAsJsonAsync(
            "api/v1/files/generate-upload-url",
            payload
        );

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Kora File URL Error: {error}", error);
        }

        return await response.Content.ReadFromJsonAsync<KoraResponse<UploadUrlResponse>>();
    }

    public async Task<ServiceResponse<KoraPayIdentityResponse>> VerifyCacAsync(IdcheckRequest req)
    {
        return await ExecuteIdentityKYBCheck<KoraPayIdentityResponse>(
            "/merchant/api/v1/identities/ng/cac",
            req
        );
    }

    public async Task<ServiceResponse<KoraPayBVNResponse>> VerifyBvnAsync(string bvn)
    {
        return await ExecuteIdentityCheck<KoraPayBVNResponse>(
            "/merchant/api/v1/identities/ng/bvn",
            bvn
        );
    }

    public async Task<ServiceResponse<KoraPayNINResponse>> VerifyNinAsync(string nin)
    {
        return await ExecuteIdentityCheck<KoraPayNINResponse>(
            "/merchant/api/v1/identities/ng/nin",
            nin
        );
    }

    /// <summary>
    /// Generic helper to handle different KoraPay identity response types.
    /// </summary>
    private async Task<ServiceResponse<T>> ExecuteIdentityCheck<T>(string endpoint, string idValue)
        where T : class
    {
        try
        {
            var payload = new { id = idValue, verification_consent = true };

            _logger.LogInformation(
                "Initiating KoraPay Verification: {Endpoint} for {Id}",
                endpoint,
                idValue
            );

            var response = await _httpClient.PostAsJsonAsync(endpoint, payload);
            var result = await response.Content.ReadFromJsonAsync<T>();

            if (response.IsSuccessStatusCode && result != null)
            {
                return new ServiceResponse<T>
                {
                    Code = 200,
                    Data = result,
                    Message = "Verification successful",
                };
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogWarning(
                "KoraPay Verification Failed [{Status}]: {Content}",
                response.StatusCode,
                errorContent
            );

            return new ServiceResponse<T>
            {
                Code = (int)response.StatusCode,
                Message = "Verification failed",
                Data = result,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "KoraPay API Exception on {Endpoint}", endpoint);
            return new ServiceResponse<T>
            {
                Code = 500,
                Message = "Internal Identity Service Error",
            };
        }
    }

    public async Task<KoraResponse<AccountHolderDetails>> GetAccountHolderAsync(string reference)
    {
        var response = await _httpClient.GetAsync(
            $"api/v1/virtual-bank-account/account-holders/{reference}"
        );

        return await HandleResponse<AccountHolderDetails>(response, "GetAccountHolder");
    }

    public async Task<KoraResponse<object>> UpdateAccountHolderKycAsync(
        string reference,
        KycUpdateRequest request
    )
    {
        var response = await _httpClient.PatchAsJsonAsync(
            $"api/v1/virtual-bank-account/account-holders/{reference}/update-kyc",
            request
        );

        return await HandleResponse<object>(response, "UpdateAccountHolderKyc");
    }

    private async Task<ServiceResponse<T>> ExecuteIdentityKYBCheck<T>(
        string endpoint,
        IdcheckRequest req
    )
        where T : class
    {
        var request = new IdcheckRequestDto
        {
            id = req.id,
            registration_type = req.registration_type,
            verification_consent = true,
        };
        try
        {
            _logger.LogInformation(
                "Initiating KoraPay Verification: {Endpoint} for {Id}",
                endpoint,
                req.id
            );

           var response = await _httpClient.PostAsJsonAsync(endpoint, request);

            // Read as the specific type T passed from the caller
            var result = await response.Content.ReadFromJsonAsync<T>();

            if (response.IsSuccessStatusCode && result != null)
            {
                return new ServiceResponse<T>
                {
                    Code = 200,
                    Data = result,
                    Message = "Verification successful",
                };
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogWarning(
                "KoraPay Verification Failed [{Status}]: {Content}",
                response.StatusCode,
                errorContent
            );

            return new ServiceResponse<T>
            {
                Code = (int)response.StatusCode,
                Message = "Verification failed",
                Data = result, // Returns the partial result/error object if Kora provided one
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "KoraPay API Exception on {Endpoint}", endpoint);
            return new ServiceResponse<T>
            {
                Code = 500,
                Message = "Internal Identity Service Error",
            };
        }
    }

    public bool IsValidWebhookSignature(string signature, string rawBody)
    {
        try
        {
            var secretKey = _configuration["ExternalServices:KoraPayAPI:SecretKey"];
            if (string.IsNullOrEmpty(secretKey) || string.IsNullOrEmpty(signature))
                return false;

            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var bodyBytes = Encoding.UTF8.GetBytes(rawBody);

            using var hmac = new HMACSHA512(keyBytes);
            var hashBytes = hmac.ComputeHash(bodyBytes);

            // Convert to hex string (Kora sends it in lowercase hex)
            var computedSignature = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

            return computedSignature.Equals(signature.ToLower());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying Korapay signature");
            return false;
        }
    }

    public async Task<KoraResponse<KoraTransaction>> VerifyTransactionAsync(
        string transactionReference
    )
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"merchant/api/v1/charges/{transactionReference}"
            );

            return await HandleResponse<KoraTransaction>(response, "VerifyTransaction");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "HTTP Error during Kora Transaction Verification for {Ref}",
                transactionReference
            );
            return new KoraResponse<KoraTransaction>
            {
                Status = false,
                Message = "Verification Request Failed",
            };
        }
    }
}
