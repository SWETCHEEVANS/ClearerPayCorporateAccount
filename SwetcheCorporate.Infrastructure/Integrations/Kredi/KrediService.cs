using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Infrastructure.Integrations.Kredi;

public class KrediService : IKrediService
{
    private readonly HttpClient _httpClient;

    public KrediService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;

        var apiKey =
            config["ExternalServices:Kredi:apikey"]
            ?? throw new ArgumentNullException("Kredi apikey missing");

        var bearerToken =
            config["ExternalServices:Kredi:token"]
            ?? throw new ArgumentNullException("Kredi token missing");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);
    }

    public async Task<KrediCustomerAccountOpenResponse> OpenCorporateAccount(KrediCustomerAccountOpen request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/v2/customers/create", request);
            var jsonString = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Kredi API Response: {jsonString}");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Kredi API Error ({response.StatusCode}): {jsonString}");
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var result = JsonSerializer.Deserialize<KrediCustomerAccountOpenResponse>(jsonString, options);
            return result;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"JSON Deserialization Error: {ex.Message}");
            Console.WriteLine($"Path: {ex.Path}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error opening Kredi account: {ex.Message}");
            throw;
        }
    }

    public async Task<List<BankData>> GetBankListAsync()
    {
        var response = await _httpClient.GetAsync("banks");
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to fetch bank list: {error}");
        }
        var result = await response.Content.ReadFromJsonAsync<KrediBankListResponse>();

        if (result == null || result.status != 200)
        {
            throw new Exception(result?.message ?? "Error retrieving banks from Kredi.");
        }
        return result.data;
    }

    public async Task<NameEnquiryResponse> ResolveAccountAsync(NameEnquiryRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("/transactions/account-enquiry", request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Name enquiry failed: {error}");
        }
        var result = await response.Content.ReadFromJsonAsync<NameEnquiryResponse>();
        if (result == null || result.status != 200)
        {
            throw new Exception(result?.message ?? "Could not resolve account name.");
        }
        return result;
    }

    public async Task<TransferResponse> InitiateTransferAsync(TransferRequestDto request)
    {
        var payload = new
        {
            transaction_reference = request.Reference,
            transaction_amount = request.Amount.ToString(),
            beneficiary_account_no = request.BeneficiaryAccountNumber,
            beneficiary_account_name = request.BeneficiaryAccountName,
            beneficiary_entity_code = request.BeneficiaryBankCode,
            beneficiary_kyc_level = request.BeneficiaryKycLevel,
            narration = request.Narration,
        };
        var response = await _httpClient.PostAsJsonAsync("transactions/transfer", payload);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Kredi Transfer Error: {error}");
        }
        return await response.Content.ReadFromJsonAsync<TransferResponse>();
    }

    public async Task<VerifyTransactionResponse> VerifyByNubanAsync(string nuban)
    {
        var response = await _httpClient.GetAsync($"transactions/beneficiary/{nuban}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Verification Failed: {error}");
        }

        return await response.Content.ReadFromJsonAsync<VerifyTransactionResponse>();
    }

    public async Task<KrediApiResponse<KrediTransferResponseData>> TransferAsync(
        KrediTransferRequest request
    )
    {
        var response = await _httpClient.PostAsJsonAsync("api/v2/transactions/transfer", request);
        var result = await response.Content.ReadFromJsonAsync<
            KrediApiResponse<KrediTransferResponseData>
        >();

        return result
            ?? new KrediApiResponse<KrediTransferResponseData>
            {
                Status = 500,
                Message = "No response from Kredi",
            };
    }
}
